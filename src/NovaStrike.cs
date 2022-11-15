namespace MMXOnline;

public class NovaStrike : Weapon
{
	public float ammoUsage {
		get { return getAmmoUsage(0); }
	}

	public NovaStrike(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		rateOfFire = 1.5f;
		index = 33;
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
		if (Global.level == null) { return 16f; }
		if (Global.level.isHyper1v1()) {
			return 0f;
		} else if (Global.level.isHyperDM()) {
			return 8f;
		}
		return 16f;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		return ammo >= (player.hasChip(3) ? 8f : 16f);
	}
}
