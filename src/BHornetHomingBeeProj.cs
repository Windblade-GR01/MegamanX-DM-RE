namespace MMXOnline;

public class BHornetHomingBeeProj : Projectile, IDamagable
{
	public Actor target;

	public Point lastMoveAmount;

	private const float maxSpeed = 150f;

	public BHornetHomingBeeProj(Weapon weapon, Point pos, int xDir, Actor target, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, "bhornet_proj_wasp_small_glowing", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		base.weapon = weapon;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		maxTime = 3f;
		projId = 377;
		destroyOnHit = true;
		shouldShieldBlock = true;
		if (target == null)
		{
			target = Global.level.getClosestTarget(pos, player.alliance, checkWalls: false, 150f);
		}
		if (target == null)
		{
			vel = new Point(xDir, 2f).normalize().times(150f);
		}
		this.target = target;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (Global.isOnFrameCycle(10))
		{
			changeSpriteIfDifferent("bhornet_proj_wasp_small", resetFrame: false);
		}
		else
		{
			changeSpriteIfDifferent("bhornet_proj_wasp_small_glowing", resetFrame: false);
		}
		if (ownedByLocalPlayer && target != null && !target.destroyed)
		{
			Point amount = pos.directionToNorm(target.getCenterPos()).times(150f);
			vel = Point.lerp(vel, amount, Global.spf * 4f);
			if (vel.magnitude > 150f)
			{
				vel = vel.normalize().times(150f);
			}
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (damage > 0f)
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
