using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class WolfSigmaHand : Actor, IDamagable
{
	private WolfSigmaFadeInShader fadeinShader;

	public Player owner;

	public Point origPos;

	public Point lungeStartPos;

	public Point origSpinCenterPos;

	public const float spinRadius = 25f;

	public bool movedOnce;

	public bool isLeft;

	public float moveAngle;

	public bool startMoving;

	public float beamTime;

	public bool beamShot;

	public bool beamLetGo;

	public Point lungeDir;

	public float lungeTime;

	public float lungeReturnTime;

	public const float lungeSpeed = 300f;

	public const float moveSpeed = 200f;

	public const float maxDistFromHeadX = 596f;

	public const float maxDistFromHeadY = 596f;

	public float offScreenTime;

	public float maxOffscreenTime = 16f;

	public WolfSigmaHandWeapon weapon;

	public Anim beamMuzzle1;

	public Anim beamMuzzle2;

	public bool isControlling
	{
		get
		{
			if (owner.weapon is WolfSigmaHandWeapon w)
			{
				return w.hand == this;
			}
			return false;
		}
	}

	public WolfSigmaHand(Point pos, Player player, bool isLeft, ushort netId, bool ownedByLocalPlayer, bool rpc = false)
		: base("sigma_wolf_hand", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		useGravity = false;
		owner = player;
		xDir = 1;
		origPos = pos;
		origSpinCenterPos = pos.addxy(0f, 25f);
		if (player?.character != null)
		{
			zIndex = player.character.zIndex + 10;
		}
		this.isLeft = isLeft;
		base.frameSpeed = 0f;
		fadeinShader = new WolfSigmaFadeInShader();
		startMoving = true;
		useFrameProjs = true;
		isPlatform = true;
		netOwner = player;
		netActorCreateId = NetActorCreateId.WolfSigmaHand;
		if (rpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		fadeinShader.update();
		if (beamMuzzle1 != null && beamMuzzle1.destroyed)
		{
			beamMuzzle1 = null;
		}
		if (beamMuzzle2 != null && beamMuzzle2.destroyed)
		{
			beamMuzzle2 = null;
		}
		if (!ownedByLocalPlayer || !startMoving || owner == null)
		{
			return;
		}
		if (owner.character != null)
		{
			if (pos.distanceTo(owner.character.getCenterPos()) > 223.5f)
			{
				float mod = 1f;
				if (beamTime > 0f)
				{
					mod = 5f;
				}
				if (lungeTime > 0f)
				{
					mod = 4f;
				}
				offScreenTime += Global.spf * mod;
				if (offScreenTime > maxOffscreenTime)
				{
					offScreenTime = maxOffscreenTime;
				}
			}
			else if (offScreenTime < maxOffscreenTime)
			{
				offScreenTime -= Global.spf * 2.5f;
				if (offScreenTime < 0f)
				{
					offScreenTime = 0f;
				}
			}
		}
		if (lungeTime > 0f)
		{
			lungeTime += Global.spf;
			base.frameSpeed = 1f;
			if (lungeTime < 0.25f)
			{
				move(lungeDir.times(300f));
				movedOnce = true;
			}
			else if (lungeTime >= 0.75f)
			{
				base.frameSpeed = 0f;
				base.frameIndex = 0;
				base.frameTime = 0f;
				lungeTime = 0f;
				lungeReturnTime = Global.spf;
			}
		}
		else if (lungeReturnTime > 0f)
		{
			if (!isControlling)
			{
				lungeReturnTime = 0f;
				return;
			}
			lungeReturnTime += Global.spf;
			float returnSpeed2 = 200f;
			Point moveAmount4 = pos.directionTo(lungeStartPos).normalize().times(Global.spf * returnSpeed2);
			move(moveAmount4, useDeltaTime: false);
			if (pos.distanceTo(lungeStartPos) < Global.spf * returnSpeed2 * 2f)
			{
				changePos(lungeStartPos);
				movedOnce = true;
				lungeReturnTime = 0f;
			}
		}
		else if (beamTime > 0f)
		{
			beamTime += Global.spf;
			base.frameSpeed = 1f;
			if ((beamTime > 0.4f || beamLetGo) && !beamShot)
			{
				playSound("WolfSigmaThunderX1", forcePlay: false, sendRpc: true);
				beamShot = true;
				new WolfSigmaBeam(new WolfSigmaBeamWeapon(), pos.addxy(0f, -10f), 1, -1, 0, owner, owner.getNextActorNetId(), rpc: true);
				new WolfSigmaBeam(new WolfSigmaBeamWeapon(), pos.addxy(0f, 10f), 1, 1, 0, owner, owner.getNextActorNetId(), rpc: true);
			}
			if (beamTime > 1f)
			{
				base.frameIndex = 0;
				base.frameSpeed = 0f;
				base.frameTime = 0f;
				beamTime = 0f;
				beamShot = false;
				beamLetGo = false;
			}
		}
		else if (isControlling && offScreenTime < maxOffscreenTime)
		{
			if (owner.input.isPressed("shoot", owner))
			{
				lungeTime = Global.spf;
				lungeStartPos = pos;
				lungeDir = owner.input.getInputDir(owner);
				if (lungeDir.isZero())
				{
					lungeDir.y = 1f;
				}
				return;
			}
			if (owner.input.isPressed("special1", owner))
			{
				beamTime = Global.spf;
				beamMuzzle1 = new Anim(pos.addxy(0f, -10f), "ws_proj_beam_muzzle", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				beamMuzzle2 = new Anim(pos.addxy(0f, 10f), "ws_proj_beam_muzzle", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true)
				{
					yDir = -1
				};
				return;
			}
			Point moveAmount3 = owner.input.getInputDir(owner);
			if (!moveAmount3.isZero())
			{
				movedOnce = true;
			}
			moveAmount3 = moveAmount3.normalize().times(Global.spf * 200f);
			move(moveAmount3, useDeltaTime: false);
			if (pos.x < 0f)
			{
				changePos(new Point(0f, pos.y));
			}
			if (pos.x > (float)Global.level.width)
			{
				changePos(new Point(Global.level.width, pos.y));
			}
			if (pos.y < 0f)
			{
				changePos(new Point(pos.x, 0f));
			}
			if (pos.y > (float)Global.level.height)
			{
				changePos(new Point(pos.x, Global.level.height));
			}
			if (Global.level.gameMode is CTF || Global.level.gameMode is ControlPoints || Global.level.gameMode is KingOfTheHill)
			{
				Point cPos = owner.character.getCenterPos();
				float xDiff = pos.x - cPos.x;
				float yDiff = pos.y - cPos.y;
				if (MathF.Abs(xDiff) > 596f)
				{
					changePos(new Point(cPos.x + 596f * (float)MathF.Sign(xDiff), pos.y));
				}
				if (MathF.Abs(yDiff) > 596f)
				{
					changePos(new Point(pos.x, cPos.y + 596f * (float)MathF.Sign(yDiff)));
				}
			}
		}
		else if (movedOnce)
		{
			float returnSpeed = 400f;
			Point moveAmount2 = pos.directionTo(origPos).normalize().times(Global.spf * returnSpeed);
			move(moveAmount2, useDeltaTime: false);
			if (pos.distanceTo(origPos) < Global.spf * returnSpeed * 2f)
			{
				changePos(origPos);
				movedOnce = false;
				moveAngle = 0f;
				offScreenTime = 0f;
			}
		}
		else
		{
			moveAngle += Global.spf * 300f;
			if (moveAngle > 360f)
			{
				moveAngle -= 360f;
			}
			Point moveAmount = new Point(25f * Helpers.cosd(moveAngle - 90f) * (float)(isLeft ? 1 : (-1)), 25f * Helpers.sind(moveAngle - 90f));
			changePos(origSpinCenterPos.add(moveAmount));
		}
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (hitbox.flag == 0)
		{
			return new GenericMeleeProj(
				weapon ?? new WolfSigmaHandWeapon(owner, this),
				centerPoint, ProjIds.SigmaHand, owner,
				owningActor: this
			);
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj)
	{
		if (canHandDamage())
		{
			proj.damager.damage = weapon.damager.damage;
		}
		else
		{
			proj.damager.damage = 0f;
		}
	}

	public bool canHandDamage()
	{
		if (base.frameIndex >= 1)
		{
			return deltaPos.magnitude > 1f;
		}
		return false;
	}

	public override void onDestroy()
	{
		base.onDestroy();
	}

	public override List<ShaderWrapper> getShaders()
	{
		if (fadeinShader.shader == null)
		{
			return null;
		}
		return new List<ShaderWrapper> { fadeinShader.shader };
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

	public bool isSemiInvincible(Player attacker, int? projId) {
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
		if (isControlling)
		{
			Global.sprites["cursorchar"].draw(0, pos.x + x, pos.y + y - 25f, 1, 1, null, 1f, 1f, 1f, 1000000L);
		}
		if (offScreenTime > 0f)
		{
			float width = Helpers.progress(offScreenTime, maxOffscreenTime) * 30f;
			float offY = -15f;
			Point topLeft = new Point(pos.x - 16f, pos.y - 5f + offY);
			Point botRight = new Point(pos.x + 16f, pos.y + offY);
			DrawWrappers.DrawRect(topLeft.x, topLeft.y, botRight.x, botRight.y, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
			DrawWrappers.DrawRect(topLeft.x + 1f, topLeft.y + 1f, topLeft.x + 1f + width, botRight.y - 1f, filled: true, Color.Yellow, 0f, 999999L);
		}
	}
}
