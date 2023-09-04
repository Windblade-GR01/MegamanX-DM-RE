namespace MMXOnline;

public class ShinMessenkou : Weapon {
	public ShinMessenkou(Player player) {
		damager = new Damager(player, 4f, 26, 0.5f);
		ammo = 0f;
		rateOfFire = 1f;
		index = 80;
		killFeedIndex = 86;
		type = 3;
		weaponBarBaseIndex = 43;
		weaponBarIndex = 37;
		maxAmmo = 28;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 14;
	}
}
