namespace MMXOnline;

public class BCrabSummonCrabProj : Projectile, IDamagable
{
	private float health = 2f;

	private int? moveDirOnce;

	private BCrabSummonBubbleProj shield;

	private BubbleCrab maverick;

	private int bounces;

	public BCrabSummonCrabProj(Weapon weapon, Point pos, Point vel, BubbleCrab maverick, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 2f, player, "bcrab_summon_crab", 13, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 306;
		base.vel = vel;
		this.maverick = maverick;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		base.collider.wallOnly = true;
		useGravity = true;
		netcodeOverride = NetcodeModel.FavorDefender;
		setIndestructableProperties();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		if (ownedByLocalPlayer)
		{
			shield = new BCrabSummonBubbleProj(maverick.weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (shield != null)
		{
			if (shield.destroyed)
			{
				shield = null;
			}
			else
			{
				shield.changePos(pos);
			}
		}
		else
		{
			patrol();
		}
	}

	public void patrol()
	{
		Actor closestTarget = Global.level.getClosestTarget(pos, base.owner.alliance, checkWalls: false, 150f, isRequesterAI: true);
		if (closestTarget != null)
		{
			if (!moveDirOnce.HasValue)
			{
				moveDirOnce = MathF.Sign(closestTarget.pos.x - pos.x);
			}
			CollideData hitGround = Global.level.checkCollisionActor(this, moveDirOnce.Value * 30, 20f);
			CollideData hitWall = Global.level.checkCollisionActor(this, (float)moveDirOnce.Value * Global.spf * 2f, -5f);
			if ((!grounded || hitGround != null) && (hitWall == null || !hitWall.isSideWallHit()))
			{
				move(new Point(moveDirOnce.Value * 100, 0f));
			}
			else
			{
				moveDirOnce = null;
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (shield == null)
		{
			if (other.isGroundHit())
			{
				stopMoving();
			}
			return;
		}
		bounces++;
		if (bounces >= 2)
		{
			stopMoving();
			return;
		}
		if ((other.hitData.normal ?? new Point(0f, -1f)).isSideways())
		{
			vel.x *= -0.5f;
			shield.startShieldBounceX();
			incPos(new Point(5 * MathF.Sign(vel.x), 0f));
			return;
		}
		vel.y *= -0.5f;
		shield.startShieldBounceY();
		if (vel.y < -300f)
		{
			vel.y = -300f;
		}
		incPos(new Point(0f, 5 * MathF.Sign(vel.y)));
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer)
		{
			maverick.crabs.Remove(this);
			shield?.destroySelf();
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (ownedByLocalPlayer)
		{
			if (projId == 34 || projId == 36 || projId == 296)
			{
				damage = health;
			}
			health -= damage;
			if (health <= 0f)
			{
				destroySelf();
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damagerAlliance != base.owner.alliance;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}
}
