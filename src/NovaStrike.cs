namespace MMXOnline;

public class NovaStrike : Weapon
{
	public const float ammoUsage = 16f;

	public NovaStrike(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		rateOfFire = 1.5f;
		index = 35;
		weaponBarBaseIndex = 42;
		weaponBarIndex = 36;
		weaponSlotIndex = 95;
		killFeedIndex = 104;
		ammo = 32f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (player.character.ownedByLocalPlayer)
		{
			player.character.changeState(new NovaStrikeState(), forceChange: true);
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		Level level = Global.level;
		if (level != null && level.isHyper1v1())
		{
			return 0f;
		}
		return 16f;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		if (player.character?.flag == null)
		{
			return ammo >= (player.hasChip(3) ? 8f : 16f);
		}
		return false;
	}
}
