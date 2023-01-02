using System;

namespace MMXOnline;

public class RyuenjinWeapon : Weapon
{
	public RyuenjinWeapon(Player player)
	{
		damager = new Damager(player, 4f, 0, 0.2f);
		index = 69;
		rateOfFire = 0.25f;
		weaponBarBaseIndex = 23;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 11;
		type = 0;
		displayName = "Ryuenjin";
		description = new string[1] { "A fiery uppercut that burns enemies." };
	}

	public static Weapon getWeaponFromIndex(Player player, int index)
	{
		return index switch
		{
			0 => new RyuenjinWeapon(player), 
			1 => new EBladeWeapon(player), 
			2 => new RisingWeapon(player), 
			_ => throw new Exception("Invalid Zero ryuenjin weapon index!"), 
		};
	}
}
