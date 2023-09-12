namespace MMXOnline;

public class BCrabShieldProj : Projectile, IDamagable
{
	public float health = 8f;

	public bool once;

	public BCrabShieldProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "bcrab_shield", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 305;
		syncScale = true;
		yScale = 0f;
		setIndestructableProperties();
		if (player.character != null)
		{
			setzIndex(player.character.zIndex - 100);
		}
		alpha = 0.75f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (!once)
		{
			if (yScale < 1f)
			{
				yScale += Global.spf * 2f;
				if (yScale > 1f)
				{
					once = true;
					yScale = 1f;
				}
			}
		}
		else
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
