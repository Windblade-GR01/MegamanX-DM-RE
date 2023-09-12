using System.Collections.Generic;

namespace MMXOnline;

public class BBuffaloIceProjGround : Projectile, IDamagable
{
	private float health = 6f;

	public BBuffaloIceProjGround(Weapon weapon, Point pos, float angle, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "bbuffalo_proj_ice", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 5f;
		projId = 337;
		destroyOnHit = true;
		playSound("frostShield");
		base.angle = angle;
		updateHitboxes();
		if (sendRpc)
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
			moveWithMovingPlatform();
		}
		updateHitboxes();
	}

	public void updateHitboxes()
	{
		if (!base.angle.HasValue)
		{
			return;
		}
		Collider obj = base.collider;
		if (obj == null)
		{
			return;
		}
		_ = obj._shape;
		if (0 == 0)
		{
			float angle360 = Helpers.to360(base.angle.Value);
			if (angle360 >= 0f && angle360 <= 45f)
			{
				base.collider._shape.points = new List<Point>
				{
					new Point(-9f, 0f),
					new Point(26f, 0f),
					new Point(26f, 30f),
					new Point(-9f, 30f)
				};
			}
			else if (angle360 > 45f && angle360 <= 135f)
			{
				base.collider._shape.points = new List<Point>
				{
					new Point(-12f, 12f),
					new Point(18f, 12f),
					new Point(18f, 47f),
					new Point(-12f, 47f)
				};
			}
			else if (angle360 > 135f && angle360 <= 225f)
			{
				base.collider._shape.points = new List<Point>
				{
					new Point(-27f, 0f),
					new Point(8f, 0f),
					new Point(8f, 30f),
					new Point(-27f, 30f)
				};
			}
			else if (angle360 > 225f)
			{
				base.collider._shape.points = new List<Point>
				{
					new Point(-12f, -12f),
					new Point(18f, -12f),
					new Point(18f, 23f),
					new Point(-12f, 23f)
				};
			}
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (ownedByLocalPlayer)
		{
			health -= damage;
			if (health <= 0f)
			{
				destroySelf();
			}
		}
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damagerAlliance != base.owner.alliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}
	
	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public override void onDestroy()
	{
		base.onDestroy();
		Anim.createGibEffect("bbuffalo_proj_ice_gibs", getCenterPos(), base.owner);
		playSound("iceBreak");
	}
}
