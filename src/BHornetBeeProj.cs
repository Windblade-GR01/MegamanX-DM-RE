using System;

namespace MMXOnline;

public class BHornetBeeProj : Projectile, IDamagable
{
	public Point lastMoveAmount;

	private const float maxSpeed = 150f;

	private float health = 2;

	public Actor latchTarget;
	private float latchLerpTime;

	public BHornetBeeProj(Weapon weapon, Point pos, int xDir, Point unitDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "bhornet_proj_wasp_small", 13, 1f, netProjId, player.ownedByLocalPlayer)
	{
		base.weapon = weapon;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		maxTime = 1.25f;
		projId = 376;
		destroyOnHit = false;
		shouldShieldBlock = true;
		vel = unitDir.times(150f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Actor actor = latchTarget;
		if (actor != null && actor.destroyed)
		{
			latchTarget = null;
		}
		if (latchTarget != null)
		{
			Helpers.decrementTime(ref latchLerpTime);
			if (latchLerpTime > 0f)
			{
				changePos(Point.lerp(pos, latchTarget.getCenterPos(), Global.spf * 5f));
			}
			incPos(latchTarget.deltaPos);
		}
	}

	public override void render(float x, float y)
	{
		if (!ownedByLocalPlayer && latchTarget != null)
		{
			base.render(x + latchTarget.deltaPos.x, y + latchTarget.deltaPos.y);
		}
		else
		{
			base.render(x, y);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (damagable is Character chr && chr.ownedByLocalPlayer)
		{
			chr.slowdownTime = Math.Max(0.05f, chr.slowdownTime);
		}
		if (ownedByLocalPlayer)
		{
			maxTime = 3f;
			if (latchTarget == null)
			{
				stopMoving();
				latchTarget = damagable.actor();
				latchLerpTime = 0.1f;
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		stopMoving();
		maxTime = 3f;
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		health -= damage;
		if (health <= 0f)
		{
			fadeSound = "explosion";
			fadeSprite = "explosion";
			destroySelf();
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damager.owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
