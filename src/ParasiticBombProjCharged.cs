namespace MMXOnline;

public class ParasiticBombProjCharged : Projectile, IDamagable
{
	public Actor host;

	public Point lastMoveAmount;

	private const float maxSpeed = 150f;

	public ParasiticBombProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, Actor host, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "parasitebomb_bee", 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		base.weapon = weapon;
		this.host = host;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		maxTime = 3f;
		projId = 54;
		destroyOnHit = true;
		shouldShieldBlock = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (ownedByLocalPlayer && !host.destroyed)
		{
			Point amount = pos.directionToNorm(host.getCenterPos()).times(120f);
			vel = Point.lerp(vel, amount, Global.spf * 5f);
			if (vel.magnitude > 120f)
			{
				vel = vel.normalize().times(120f);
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
