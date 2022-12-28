using System;

namespace MMXOnline;

public class GrenadeProj : Projectile, IDamagable
{
	public IDamagable target;

	private int type;

	private bool planted;

	private Player player;

	private int framesNotMoved;

	private float health = 2f;

	public GrenadeProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, IDamagable target, Point cursorPos, int chargeLevel, ushort netProjId)
		: base(weapon, pos, xDir, 300f, 0f, player, "axl_grenade", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		this.target = target;
		if (player != null && player.axlLoadout?.blastLauncherAlt == 1)
		{
			type = 1;
			speed = 250f;
		}
		if (type == 1)
		{
			fadeSound = "explosion";
			fadeSprite = "explosion";
		}
		vel.x = speed * bulletDir.x;
		vel.y = speed * bulletDir.y;
		projId = 184;
		useGravity = true;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
		reflectableByFlameBurner = true;
		this.player = player;
		updateAngle();
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		updateAngle();
		if (MathF.Abs(vel.y) < 0.5f && grounded)
		{
			vel.y = 0f;
			vel.x *= 0.5f;
		}
		if (MathF.Abs(vel.x) < 1f)
		{
			vel.x = 0f;
		}
		if (deltaPos.isCloseToZero())
		{
			framesNotMoved++;
		}
		if (type == 1 && (vel.isZero() || framesNotMoved > 1) && !planted)
		{
			changeSprite("axl_grenade_mine", resetFrame: true);
			planted = true;
		}
		if (planted)
		{
			if (Global.level?.levelData?.name != "sigma1")
			{
				isStatic = true;
			}
			foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, 1f, null, typeof(Wall)))
			{
				if (trigger?.gameObject is Wall hitWall && hitWall.isMoving)
				{
					move(hitWall.deltaMove, useDeltaTime: false);
					break;
				}
			}
		}
		if (time > 2f && type == 0)
		{
			destroySelf();
		}
	}

	public void updateAngle()
	{
		if (vel.magnitude > 50f)
		{
			base.angle = MathF.Atan2(vel.y, vel.x) * 180f / (float)Math.PI;
		}
		xDir = 1;
	}

	public override void onCollision(CollideData other)
	{
		if (!ownedByLocalPlayer)
		{
			return;
		}
		base.onCollision(other);
		if (other.gameObject is IDamagable damagable && damagable.canBeDamaged(base.owner.alliance, base.owner.id, projId) && !vel.isZero() && type == 0)
		{
			destroySelf();
		}
		else
		{
			if (!(other.gameObject is Wall))
			{
				return;
			}
			Point? normal = other.hitData.normal;
			if (normal.HasValue)
			{
				if (normal.Value.x != 0f)
				{
					vel.x *= -0.5f;
				}
				if (normal.Value.y != 0f)
				{
					vel.y *= -0.5f;
				}
				if (type == 1)
				{
					vel.x = 0f;
					vel.y = MathF.Sign(vel.y);
				}
			}
		}
	}

	public override void onDestroy()
	{
		if (ownedByLocalPlayer && type == 0)
		{
			new GrenadeExplosionProj(weapon, pos, xDir, player, type, target, Math.Sign(vel.x), player.getNextActorNetId());
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (type == 1)
		{
			health -= damage;
			if (health < 0f)
			{
				health = 0f;
				destroySelf();
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		if (sprite.name == "axl_grenade_mine")
		{
			return base.owner.alliance != damagerAlliance;
		}
		return false;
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

	public void detonate()
	{
		playSound("detonate", forcePlay: false, sendRpc: true);
		new GrenadeExplosionProj(weapon, pos, xDir, player, type, target, Math.Sign(vel.x), player.getNextActorNetId());
		destroySelfNoEffect();
	}
}
