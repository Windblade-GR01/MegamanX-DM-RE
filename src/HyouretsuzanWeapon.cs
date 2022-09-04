using System;

namespace MMXOnline;

public class HyouretsuzanWeapon : Weapon
{
	public HyouretsuzanWeapon(Player player)
	{
		damager = new Damager(player, 4f, 12, 0.5f);
		index = 68;
		rateOfFire = 0f;
		weaponBarBaseIndex = 24;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 12;
		type = 0;
		displayName = "Hyouretsuzan";
		description = new string[1] { "A dive attack that can freeze enemies." };
	}

	public static Weapon getWeaponFromIndex(Player player, int index)
	{
		return index switch
		{
			0 => new HyouretsuzanWeapon(player), 
			1 => new RakukojinWeapon(player), 
			2 => new QuakeBlazerWeapon(player), 
			3 => new DropKickWeapon(player), 
			_ => throw new Exception("Invalid Zero hyouretsuzan weapon index!"), 
		};
	}
}
