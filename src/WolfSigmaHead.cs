using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class WolfSigmaHead : Actor, IDamagable
{
	public Player owner;

	private WolfSigmaFadeInShader fadeinShader;

	public float shootTime;

	public float shootComponentX;

	public float shootXDir;

	public bool isBall;

	public float explodeTime;

	private float projTime;

	private float flameSoundTime;

	public float tauntTime;

	private Point startPos;

	public bool isControlling => owner.weapon is WolfSigmaHeadWeapon;

	public WolfSigmaHead(Point pos, Player player, ushort netId, bool ownedByLocalPlayer, bool rpc = false)
		: base("sigma_wolf_head", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		useGravity = false;
		owner = player;
		xDir = 1;
		zIndex = -2000003L;
		fadeinShader = new WolfSigmaFadeInShader();
		base.frameSpeed = 0f;
		base.frameIndex = 0;
		netOwner = player;
		netActorCreateId = NetActorCreateId.WolfSigmaHead;
		if (rpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void onStart()
	{
		base.onStart();
		startPos = pos;
	}

	public override List<Shader> getShaders()
	{
		if (fadeinShader.shader == null)
		{
			return null;
		}
		return new List<Shader> { fadeinShader.shader };
	}

	public override void update()
	{
		base.update();
		stopMoving();
		changePos(startPos);
		if (explodeTime > 0f)
		{
			base.frameIndex = 2;
			explodeTime += Global.spf;
			visible = Global.isOnFrameCycle(5);
			if (explodeTime > 3f)
			{
				destroySelf();
			}
			return;
		}
		updateProjectileCooldown();
		fadeinShader.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (tauntTime > 0f)
		{
			if (sprite.loopCount > 3)
			{
				tauntTime = 0f;
				changeSprite("sigma_wolf_head", resetFrame: true);
				base.frameSpeed = 0f;
				base.frameIndex = 0;
				owner.character.visible = true;
			}
		}
		else if (shootTime > 0f)
		{
			shootTime += Global.spf;
			if (shootTime < 0.5f)
			{
				base.frameIndex = (Global.isOnFrameCycle(5) ? 1 : 0);
			}
			else
			{
				if (!(shootTime >= 0.5f))
				{
					return;
				}
				base.frameIndex = 0;
				shootComponentX += Global.spf * shootXDir;
				projTime += Global.spf;
				Point dir = new Point(shootComponentX, 1f);
				if (isBall)
				{
					if (projTime > 0.2f)
					{
						projTime = 0f;
						new WolfSigmaBall(owner.weapons[1], pos.addxy(0f, 30f), dir, owner, owner.getNextActorNetId(), rpc: true);
					}
				}
				else
				{
					flameSoundTime += Global.spf;
					if (flameSoundTime > 0.2f)
					{
						flameSoundTime = 0f;
						playSound("fireWave");
					}
					if (projTime > 0.06f)
					{
						projTime = 0f;
						new WolfSigmaFlame(owner.weapons[1], pos.addxy(0f, 35f), dir, owner, owner.getNextActorNetId(), rpc: true);
					}
				}
				if ((shootXDir == 1f && shootComponentX >= 1f) || (shootXDir == -1f && shootComponentX <= -1f))
				{
					shootTime = 0f;
				}
			}
		}
		else if (isControlling && (owner.input.isPressed("shoot", owner) || owner.input.isPressed("special1", owner)))
		{
			shootTime = Global.spf;
			isBall = owner.input.isPressed("shoot", owner);
			shootComponentX = -1f;
			shootXDir = 1f;
			if (owner.input.isHeld("right", owner))
			{
				shootComponentX = 1f;
				shootXDir = -1f;
			}
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId)
	{
		return true;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (visible)
		{
			if (isControlling && explodeTime == 0f)
			{
				Global.sprites["cursorchar"].draw(0, pos.x + x, pos.y + y - 25f, 1, 1, null, 1f, 1f, 1f, 1000000L);
			}
			Global.sprites["sigma_wolf_body"].draw(0, pos.x + x, pos.y + y + 57f, 1, 1, null, alpha, 1f, 1f, -3999900L, getShaders());
		}
	}

	public void explode()
	{
		if (explodeTime == 0f)
		{
			explodeTime = Global.spf;
		}
	}
}
