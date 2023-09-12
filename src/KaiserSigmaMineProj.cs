namespace MMXOnline;

public class KaiserSigmaMineProj : Projectile, IDamagable
{
	private bool firstHit;

	private float hitWallCooldown;

	private float health = 3f;

	private int type;

	private bool startWall;

	public KaiserSigmaMineProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 4f, player, "sigma3_kaiser_mine", 26, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 389;
		maxTime = 4f;
		this.type = type;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		netcodeOverride = NetcodeModel.FavorDefender;
		if (type == 1)
		{
			vel.y = 150f;
			vel = vel.normalize().times(speed);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		if (Global.level.checkCollisionShape(base.collider.shape, null) != null)
		{
			startWall = true;
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		Helpers.decrementTime(ref hitWallCooldown);
		if (startWall && Global.level.checkCollisionShape(base.collider.shape, null) == null)
		{
			startWall = false;
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer && !(hitWallCooldown > 0f) && !startWall)
		{
			bool didHit = false;
			if (!firstHit && type == 0)
			{
				firstHit = true;
				vel.x *= -1f;
				vel.y = 0f - speed;
				vel = vel.normalize().times(speed);
				didHit = true;
			}
			else if (other.isSideWallHit())
			{
				vel.x *= -1f;
				vel = vel.normalize().times(speed);
				didHit = true;
			}
			else if (other.isCeilingHit() || other.isGroundHit())
			{
				vel.y *= -1f;
				vel = vel.normalize().times(speed);
				didHit = true;
			}
			if (didHit)
			{
				hitWallCooldown = 0.1f;
			}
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
