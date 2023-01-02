using System;

namespace MMXOnline;

public class RakuhouhaWeapon : Weapon
{
	public RakuhouhaWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		ammo = 0f;
		rateOfFire = 1f;
		index = 73;
		weaponBarBaseIndex = 27;
		weaponBarIndex = 33;
		killFeedIndex = 16;
		weaponSlotIndex = 51;
		type = 0;
		displayName = "Rakuhouha";
		description = new string[2] { "Channels stored energy in one blast.", "Energy cost: 16" };
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return 16f;
	}

	public static Weapon getWeaponFromIndex(Player player, int index)
	{
		return index switch
		{
			0 => new RakuhouhaWeapon(player), 
			1 => new CFlasher(player), 
			2 => new RekkohaWeapon(player), 
			_ => throw new Exception("Invalid Zero hyouretsuzan weapon index!"), 
		};
	}
}
