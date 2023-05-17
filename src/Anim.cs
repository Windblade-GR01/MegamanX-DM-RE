using System;
using System.Collections.Generic;
using System.Linq;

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

	public ShaderWrapper fadeBlackShader;

	public ShaderWrapper viralSigmaShader;

	public Anim(Point pos, string spriteName, int xDir, ushort? netId, bool destroyOnEnd, bool sendRpc = false, bool ownedByLocalPlayer = true, Actor host = null, long? zIndex = null, Actor zIndexRelActor = null, bool fadeIn = false, bool hasRaColorShader = false)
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
			playSound("MaverickDieStart", forcePlay: false, sendRpc: true);
		}
		if (spriteName.StartsWith("drlight"))
		{
			int num = Helpers.randomRange(0, 4);
			if (num == 0)
			{
			addMusicSource("drlight", getCenterPos(), moveWithActor: false);
			}
			if (num == 1)
			{
			addMusicSource("drlight2", getCenterPos(), moveWithActor: false);
			}
			if (num == 2)
			{
			addMusicSource("drlight4", getCenterPos(), moveWithActor: false);
			}
			if (num == 3)
			{
			addMusicSource("drlight5", getCenterPos(), moveWithActor: false);
			}
			if (num == 4)
			{
			addMusicSource("drlight6", getCenterPos(), moveWithActor: false);
			}
		}
		if (spriteName.StartsWith("cannon_muzzle"))
		{
			base.angle = 0f;
			setzIndex(1000000L);
		}
		if (spriteName == "risingspecter_muzzle")
		{
			xScale = 1f;
			yScale = 1f;
			setzIndex(2000000L);
		}
		if (spriteName == "csnail_shell_spin")
		{
			base.angle = 0f;
		}
		if (!ownedByLocalPlayer)
		{
			if (spriteName == "spiralmagnum_shell" || spriteName == "plasmagun_effect")
			{
				base.angle = 0f;
			}
			if (spriteName == "spiralmagnum_shell" && base.collider != null)
			{
				base.collider.wallOnly = true;
			}
		}
		switch (spriteName)
		{
		case "sigma3_kaiser_empty":
		case "sigma3_kaiser_exhaust":
			base.zIndex = -2999000L;
			break;
		case "hover_exhaust":
			base.zIndex = -2000100L;
			break;
		case "bbuffalo_anim_exhaust":
			base.zIndex = -2999000L;
			break;
		case "drdoppler_barrier":
			alpha = 0.5f;
			break;
		case "drdoppler_coat":
			fadeOut = true;
			break;
		case "sigma3_kaiser_empty_fadeout":
			setFadeOut(0.25f);
			break;
		}
		if (zIndex.HasValue)
		{
			base.zIndex = (zIndexRelActor?.zIndex ?? 0) + zIndex.Value;
		}
		if (fadeIn)
		{
			this.fadeIn = true;
			alpha = 0f;
		}
		if (hasRaColorShader)
		{
			setRaColorShader();
		}
		if (sendRpc && ownedByLocalPlayer && netId.HasValue)
		{
			byte[] xBytes = BitConverter.GetBytes(pos.x);
			byte[] yBytes = BitConverter.GetBytes(pos.y);
			byte[] netProjIdByte = BitConverter.GetBytes(netId.Value);
			byte[] spriteIndexBytes = BitConverter.GetBytes((ushort)Global.spriteNames.IndexOf(spriteName));
			List<byte> bytes = new List<byte>
			{
				netProjIdByte[0],
				netProjIdByte[1],
				spriteIndexBytes[0],
				spriteIndexBytes[1],
				xBytes[0],
				xBytes[1],
				xBytes[2],
				xBytes[3],
				yBytes[0],
				yBytes[1],
				yBytes[2],
				yBytes[3],
				(byte)(xDir + 128)
			};
			if (zIndex.HasValue || (zIndexRelActor != null && zIndexRelActor.netId.HasValue) || fadeIn || hasRaColorShader)
			{
				bytes.AddRange(Helpers.serialize(new RPCAnimModel
				{
					zIndex = zIndex,
					zIndexRelActorNetId = zIndexRelActor?.netId,
					fadeIn = fadeIn,
					hasRaColorShader = hasRaColorShader
				}));
			}
			Global.serverClient?.rpc(RPC.createAnim, bytes.ToArray());
		}
	}

	private bool isMaverickDeathAnim(string spriteName)
	{
		return new string[30]
		{
			"chillp_die", "sparkm_die", "armoreda_die", "armoreda_na_die", "launcho_die", "boomerk_die", "boomerk_bald_die", "stingc_die", "storme_die", "flamem_die",
			"wsponge_die", "wheelg_die", "bcrab_die", "fstag_die", "morphmc_die", "morphm_die", "magnac_die", "magnac_notail_die", "csnail_die", "overdriveo_die",
			"fakezero_die", "bbuffalo_die", "tseahorse_die", "tunnelr_die", "voltc_die", "crushc_die", "neont_die", "gbeetle_die", "bhornet_die", "drdoppler_die"
		}.Any((string s) => s == spriteName);
	}

	public override void update()
	{
		base.update();
		if (sprite == null) {
			time += Global.spf;
			goto skip;
		}
		if (sprite.name == "risingspecter_muzzle")
		{
			float sin = MathF.Sin(Global.time * 100f);
			float sinDamp = Helpers.clamp01(1f - time / 0.5f);
			xScale = (0.75f + sin * 0.25f) * sinDamp;
			yScale = xScale;
		}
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
			alpha = Helpers.clamp01(time / sprite.getAnimLength());
		}
		else if (fadeOut)
		{
			alpha = Helpers.clamp01(1f - time / sprite.getAnimLength());
		}
		if (grow)
		{
			xScale = 1f + 2f * Helpers.clamp01(time / sprite.getAnimLength());
			yScale = 1f + 2f * Helpers.clamp01(time / sprite.getAnimLength());
		}
		if (sprite.name == "sigma3_kaiser_virus_return")
		{
			xScale -= Global.spf * 2.5f;
			yScale = xScale;
			if (xScale < 0f)
			{
				xScale = 0f;
				yScale = 0f;
			}
		}
		skip:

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

	public override List<ShaderWrapper> getShaders()
	{
		if (maverickFade && Global.shaderWrappers.ContainsKey("fadeBlack"))
		{
			if (fadeBlackShader == null)
			{
				fadeBlackShader = new ShaderWrapper("fadeBlack");
				fadeBlackShader.SetUniform("alpha", 1f);
			}
			return new List<ShaderWrapper> { fadeBlackShader };
		}
		if (sprite.name.Contains("sigma2_viral_") && Global.shaderWrappers.ContainsKey("viralsigma"))
		{
			if (viralSigmaShader == null)
			{
				viralSigmaShader = new ShaderWrapper("viralsigma");
			}
			viralSigmaShader?.SetUniform("palette", 6);
			viralSigmaShader?.SetUniform("paletteTexture", Global.textures["paletteViralSigma"]);
			return new List<ShaderWrapper> { viralSigmaShader };
		}
		return base.getShaders();
	}

	public static void createGibEffect(string spriteName, Point centerPos, Player player, GibPattern gibPattern = GibPattern.Radial, float randVelStart = 100f, float randVelEnd = 200f, float randDistStart = 0f, float randDistEnd = 25f, bool sendRpc = false)
	{
		Sprite sprite = Global.sprites[spriteName];
		float startAngle = 0f;
		for (int i = 0; i < sprite.frames.Count; i++)
		{
			float angle = Helpers.randomRange(0, 360);
			if (gibPattern == GibPattern.Radial || gibPattern == GibPattern.SemiCircle)
			{
				angle = startAngle;
				angle += (float)Helpers.randomRange(-10, 10);
			}
			float randVel = Helpers.randomRange(randVelStart, randVelEnd);
			float randDist = Helpers.randomRange(randDistStart, randDistEnd);
			float compX = Helpers.cosd(angle);
			float compY = Helpers.sind(angle);
			new Anim(centerPos.addxy(compX * randDist, compY * randDist), spriteName, 1, sendRpc ? new ushort?(player.getNextActorNetId()) : null, destroyOnEnd: false, sendRpc)
			{
				useGravity = true,
				ttl = 0.75f,
				vel = new Point(compX * randVel, compY * randVel * 1.25f),
				frameSpeed = 0f,
				frameIndex = i
			};
			switch (gibPattern)
			{
			case GibPattern.Radial:
				startAngle -= (float)(360 / sprite.frames.Count);
				break;
			case GibPattern.SemiCircle:
				startAngle -= (float)(180 / sprite.frames.Count);
				break;
			}
		}
	}

	public void setFadeOut(float timeToLive)
	{
		fadeOut = true;
		ttl = timeToLive;
		time = 0f;
		sprite.restart();
	}
}
