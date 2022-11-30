namespace MMXOnline;

public class CFlasher : Weapon
{
	public CFlasher(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.5f);
		ammo = 0f;
		rateOfFire = 0.75f;
		index = 73;
		weaponBarBaseIndex = 41;
		weaponBarIndex = 35;
		killFeedIndex = 81;
		weaponSlotIndex = 64;
		type = 1;
		displayName = "C-Flasher";
		description = new string[2] { "A less damaging blast that can pierce enemies.", "Energy cost: 8" };
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return 8f;
	}
}
