namespace MMXOnline;

public class NovaStrike : Weapon
{
	public static int exAmmo = 28;
	public static int minimumAmmo = 16;

	public float ammoUsage {
		get { return getAmmoUsage(0); }
	}

	public NovaStrike(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.5f);
		if (player?.character != null && player.character.trailActive == true) {
			damager.damage = 4f;
			damager.flinch = 26;
		}
		rateOfFire = 1.5f;
		index = 33;
		weaponBarBaseIndex = 42;
		weaponBarIndex = 36;
		weaponSlotIndex = 95;
		killFeedIndex = 104;
		ammo = 16f;
		maxAmmo = 32f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (player.character.ownedByLocalPlayer)
		{
			int novaPower = 1;
			if (ammo >= NovaStrike.exAmmo) { novaPower = 2; }
			if (ammo < NovaStrike.minimumAmmo) {novaPower = 0; }
			player.character.changeState(new NovaStrikeState(novaPower), forceChange: true);
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (ammo >= minimumAmmo) {
			return minimumAmmo;
		}
		return 0;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		return true;
	}
}
