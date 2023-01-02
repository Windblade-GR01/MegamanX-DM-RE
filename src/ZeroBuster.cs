using System.Collections.Generic;

namespace MMXOnline;

public class ZeroBuster : Weapon
{
	public ZeroBuster()
	{
		index = 0;
		killFeedIndex = 160;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 0;
		shootSounds = new List<string> { "buster", "buster2", "buster3", "buster4" };
		rateOfFire = 0.15f;
		displayName = "Z-Buster";
		description = new string[1] { "Shoot uncharged Z-Buster with ATTACK." };
		type = 2;
	}
}
