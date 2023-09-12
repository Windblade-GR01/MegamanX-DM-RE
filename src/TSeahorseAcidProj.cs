namespace MMXOnline;

public class TSeahorseAcidProj : Projectile, IDamagable
{
	private bool firstHit;

	private float hitWallCooldown;

	private float health = 3f;

	public TSeahorseAcidProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "tseahorse_proj_acid_start", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 342;
		maxTime = 2f;
		useGravity = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		checkBigAcidUnderwater();
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (sprite.name.EndsWith("_start"))
		{
			if (isAnimOver())
			{
				changeSprite("tseahorse_proj_acid", resetFrame: true);
				vel = new Point(xDir * 125, 0f);
				speed = 125f;
			}
		}
		else
		{
			Helpers.decrementTime(ref hitWallCooldown);
			checkBigAcidUnderwater();
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (!ownedByLocalPlayer || hitWallCooldown > 0f)
		{
			return;
		}
		bool didHit = false;
		bool wasSideHit = false;
		int moveDirX = MathF.Sign(vel.x);
		if (!firstHit)
		{
			firstHit = true;
			vel.x *= -1f;
			vel.y = (0f - speed) * 0.25f;
			didHit = true;
			wasSideHit = true;
		}
		else if (other.isSideWallHit())
		{
			vel.x *= -1f;
			didHit = true;
			wasSideHit = true;
		}
		else if (other.isCeilingHit() || other.isGroundHit())
		{
			acidSplashEffect(other, ProjIds.TSeahorseAcid1);
			vel.y *= -1f;
			didHit = true;
			destroySelf();
		}
		if (didHit)
		{
			hitWallCooldown = 0.1f;
			if (wasSideHit)
			{
				new AcidBurstProjSmall(weapon, other.getHitPointSafe().addxy(-5 * moveDirX, 0f), 1, new Point(-moveDirX * 50, 0f), ProjIds.TSeahorseAcid1, base.owner, base.owner.getNextActorNetId(), rpc: true);
				new AcidBurstProjSmall(weapon, other.getHitPointSafe().addxy(-5 * moveDirX, 0f), 1, new Point(-moveDirX * 100, 0f), ProjIds.TSeahorseAcid1, base.owner, base.owner.getNextActorNetId(), rpc: true);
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
				Anim.createGibEffect("tseahorse_acid_gib", pos, owner, GibPattern.Random, 100f, 200f, 0f, 25f, sendRpc: true);
			}
		}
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

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
