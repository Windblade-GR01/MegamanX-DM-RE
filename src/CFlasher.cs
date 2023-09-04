namespace MMXOnline;

public class CFlasher : Weapon
{
	public CFlasher(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.5f);
		ammo = 0f;
		rateOfFire = 1f;
		index = 75;
		weaponBarBaseIndex = 41;
		weaponBarIndex = 35;
		killFeedIndex = 81;
		weaponSlotIndex = 64;
		type = 1;
		displayName = "Messenkou";
		description = new string[2] { "A less damaging blast that can pierce enemies.", "Energy cost: 7" };
		maxAmmo = 28;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 7;
	}
}
