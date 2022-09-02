using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class Anim : Actor
{
	private bool destroyOnEnd;

	public float? ttl;

	public float time;

	public Point acc;

	public Actor host;

	public bool fadeIn;

	public bool fadeOut;

	public bool blink;

	public bool maverickFade;

	public bool grow;

	public Shader fadeBlackShader;

	public Anim(Point pos, string spriteName, int xDir, ushort? netId, bool destroyOnEnd, bool sendRpc = false, bool ownedByLocalPlayer = true, Actor host = null)
		: base(spriteName, new Point(pos.x, pos.y), netId, ownedByLocalPlayer, dontAddToLevel: true)
	{
		this.host = host;
		useGravity = false;
		base.xDir = xDir;
		this.destroyOnEnd = destroyOnEnd;
		Global.level.gameObjects.Add(this);
		if (isMaverickDeathAnim(spriteName))
		{
			maverickFade = true;
			setzIndex(-2000001L);
			playSound("maverickDie", forcePlay: false, sendRpc: true);
		}
		if (spriteName.StartsWith("drlight"))
		{
			addMusicSource("drlight", getCenterPos(), moveWithActor: false);
		}
		if (spriteName.StartsWith("cannon_muzzle"))
		{
			pixelPerfectRotation = true;
			base.angle = 0f;
			setzIndex(1000000L);
		}
		if (!ownedByLocalPlayer)
		{
			if (spriteName == "spiralmagnum_shell" || spriteName == "plasmagun_effect")
			{
				pixelPerfectRotation = true;
				base.angle = 0f;
			}
			if (spriteName == "spiralmagnum_shell")
			{
				base.collider.wallOnly = true;
			}
		}
		if (sendRpc && ownedByLocalPlayer)
		{
			byte[] xBytes = BitConverter.GetBytes(pos.x);
			byte[] yBytes = BitConverter.GetBytes(pos.y);
			byte[] netProjIdByte = BitConverter.GetBytes(netId.Value);
			int num = Global.spriteNames.IndexOf(spriteName);
			if (num == -1)
			{
				DevConsole.log(spriteName);
			}
			byte[] spriteIndexBytes = BitConverter.GetBytes((ushort)num);
			Global.serverClient?.rpc(RPC.createAnim, netProjIdByte[0], netProjIdByte[1], spriteIndexBytes[0], spriteIndexBytes[1], xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], (byte)(xDir + 128));
		}
	}

	private bool isMaverickDeathAnim(string spriteName)
	{
		return new string[10] { "chillp_die", "sparkm_die", "armoreda_die", "armoreda_na_die", "launcho_die", "boomerk_die", "boomerk_bald_die", "stingc_die", "storme_die", "flamem_die" }.Any((string s) => s == spriteName);
	}

	public override void update()
	{
		base.update();
		if (blink)
		{
			visible = Global.isOnFrameCycle(5);
		}
		if (!acc.isZero())
		{
			vel.inc(acc.times(Global.spf));
		}
		if (destroyOnEnd && isAnimOver())
		{
			destroySelf();
			return;
		}
		if (maverickFade && fadeBlackShader != null)
		{
			float blackTime = Helpers.clamp01((time - 2.5f) * 1f);
			float fadeTime = 1f - Helpers.clamp01((time - 5f) * 2f);
			fadeBlackShader.SetUniform("factor", blackTime);
			fadeBlackShader.SetUniform("alpha", fadeTime);
		}
		time += Global.spf;
		if (fadeIn)
		{
			alpha = Helpers.clamp01(base.animTime / sprite.getAnimLength());
		}
		else if (fadeOut)
		{
			alpha = Helpers.clamp01(1f - base.animTime / sprite.getAnimLength());
		}
		if (grow)
		{
			xScale = 1f + 2f * Helpers.clamp01(base.animTime / sprite.getAnimLength());
			yScale = 1f + 2f * Helpers.clamp01(base.animTime / sprite.getAnimLength());
		}
		if (ttl.HasValue && time > ttl.Value)
		{
			destroySelf();
			return;
		}
		int leeway = 500;
		if (pos.x > (float)(Global.level.width + leeway) || pos.x < (float)(-leeway) || pos.y > (float)(Global.level.height + leeway) || pos.y < (float)(-leeway))
		{
			destroySelf();
		}
		else if (host != null && host.destroyed)
		{
			destroySelf();
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (host == null)
		{
			return;
		}
		if (sprite.name == "plasmagun_effect")
		{
			if (ownedByLocalPlayer)
			{
				Character chr = host as Character;
				Point bulletPos = chr.getAxlBulletPos();
				base.angle = chr.getShootAngle(ignoreXDir: true);
				changePos(bulletPos);
			}
		}
		else
		{
			incPos(host.deltaPos);
		}
	}

	public override List<Shader> getShaders()
	{
		if (maverickFade && Global.shaders.ContainsKey("fadeBlack"))
		{
			if (fadeBlackShader == null)
			{
				fadeBlackShader = Helpers.cloneShader("fadeBlack");
			}
			return new List<Shader> { fadeBlackShader };
		}
		return base.getShaders();
	}

	public static void createGibEffect(string spriteName, Point centerPos, Player player)
	{
		Sprite sprite = Global.sprites[spriteName];
		for (int i = 0; i < sprite.frames.Count; i++)
		{
			float degrees = Helpers.randomRange(0, 360);
			float randDist = Helpers.randomRange(0, 25);
			float randVel = Helpers.randomRange(0, 300);
			float compX = Helpers.cosd(degrees);
			float compY = Helpers.sind(degrees);
			new Anim(centerPos.addxy(compX * randDist, compY * randDist), spriteName, 1, player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				useGravity = true,
				ttl = 0.75f,
				vel = new Point(compX * randVel, compY * randVel),
				frameSpeed = 0f,
				frameIndex = i
			};
		}
	}
}
