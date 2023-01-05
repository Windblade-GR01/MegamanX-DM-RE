using System;

namespace MMXOnline;

public class KaiserSigmaMissileProj : Projectile
{
	public Actor target;

	public float smokeTime;

	public float maxSpeed = 150f;

	public float health = 2f;

	public KaiserSigmaMissileProj(Weapon weapon, Point pos, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 2f, player, "sigma3_kaiser_missile", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 386;
		maxTime = 2f;
		fadeOnAutoDestroy = true;
		reflectableByFlameBurner= true;
		netcodeOverride = NetcodeModel.FavorDefender;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		base.angle = 270f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (ownedByLocalPlayer)
		{
			if (!Global.level.gameObjects.Contains(target))
			{
				target = null;
			}
			if (target != null && time < 3f)
			{
				Point dTo = pos.directionTo(target.getCenterPos()).normalize();
				float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
				destAngle = Helpers.to360(destAngle);
				base.angle = Helpers.lerpAngle(base.angle.Value, destAngle, Global.spf * 3f);
			}
			if ((double)time >= 0.1 && target == null)
			{
				target = Global.level.getClosestTarget(pos, damager.owner.alliance, checkWalls: false, 298f);
			}
			vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
			vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
		}
		smokeTime += Global.spf;
		if ((double)smokeTime > 0.2)
		{
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", 1, null, destroyOnEnd: true);
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		health -= damage;
		if (health <= 0f)
		{
			destroySelf();
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damager.owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId)
	{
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
