namespace MMXOnline;

public class FrostShieldProjGround : Projectile, IDamagable
{
	private float health = 3f;

	public FrostShieldProjGround(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "frostshield_ground_start", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 3f;
		projId = 70;
		destroyOnHit = true;
		isShield = true;
		playSound("frostShield");
		if (rpc) {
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
		return damagerAlliance != base.owner.alliance;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}

	public bool isInvincible(Player attacker, int? projId)
	{
		return false;
		/*
		if (!projId.HasValue)
		{
			return true;
		}
		return !Damager.canDamageFrostShield(projId.Value);
		*/
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public override void onDestroy()
	{
		base.onDestroy();
		breakFreeze(base.owner);
	}
}
