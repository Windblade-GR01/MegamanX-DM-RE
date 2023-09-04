namespace MMXOnline;

public class DarkHoldWeapon : Weapon {
	public DarkHoldWeapon() {
		ammo = 0f;
		rateOfFire = 1f;
		index = 93;
		type = 4;
		killFeedIndex = 175;
		weaponBarBaseIndex = 69;
		weaponBarIndex = 58;
		weaponSlotIndex = 122;
		maxAmmo = 28;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 14;
	}
}
