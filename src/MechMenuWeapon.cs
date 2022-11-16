namespace MMXOnline;

public class MechMenuWeapon : Weapon
{
	public bool isMenuOpened;

	public MechMenuWeapon()
	{
		//ammo = 0;
		index = 90;
		weaponSlotIndex = 46;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		return false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}
}