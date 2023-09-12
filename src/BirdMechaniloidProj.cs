namespace MMXOnline;

public class BirdMechaniloidProj : Projectile, IDamagable
{
	public Actor target;

	public float smokeTime;

	public float maxSpeed = 150f;

	private float health = 4f;

	private int state;

	public BirdMechaniloidProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "sigma2_bird", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 286;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		destroyOnHit = true;
		vel = new Point(0f, -100f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (MathF.Abs(deltaPos.x) > 100f * Global.spf)
		{
			damager.damage = 6f;
			damager.flinch = 26;
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (isUnderwater())
		{
			destroySelf();
		}
		else if (state == 0)
		{
			vel.y = Helpers.lerp(vel.y, 0f, Global.spf * 5f);
			if (MathF.Abs(vel.y) < 10f)
			{
				state = 1;
				vel.y = 0f;
			}
		}
		else if (state == 1)
		{
			maxTime = 2f;
			if (MathF.Abs(vel.x) < 200f)
			{
				vel.x += (float)(xDir * 500) * Global.spf;
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			destroySelf();
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		health -= damage;
		if (health <= 0f)
		{
			health = 0f;
			if (ownedByLocalPlayer)
			{
				destroySelf();
			}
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

	public override void onDestroy()
	{
		base.onDestroy();
		base.owner.mechaniloids.Remove(this);
	}
}
