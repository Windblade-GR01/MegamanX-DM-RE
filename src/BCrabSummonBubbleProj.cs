namespace MMXOnline;

public class BCrabSummonBubbleProj : Projectile, IDamagable
{
	private float health = 2f;

	public BCrabSummonBubbleProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "bcrab_summon_bubble", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 307;
		setIndestructableProperties();
		syncScale = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			updateBubbleBounce();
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
