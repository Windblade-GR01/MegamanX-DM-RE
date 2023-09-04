namespace MMXOnline;

public class RekkohaWeapon : Weapon {
	public RekkohaWeapon(Player player) {
		damager = new Damager(player, 4f, 26, 0.5f);
		ammo = 0f;
		rateOfFire = 2f;
		index = 74;
		weaponBarBaseIndex = 40;
		weaponBarIndex = 34;
		killFeedIndex = 38;
		weaponSlotIndex = 63;
		type = 2;
		displayName = "Rekkouha";
		description = new string[2] { "Summon down pillars of light energy.", "Energy cost: 28" };
		maxAmmo = 28;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 28;
	}
}
