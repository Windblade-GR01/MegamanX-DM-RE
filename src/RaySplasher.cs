using System.Collections.Generic;

namespace MMXOnline;

public class RaySplasher : Weapon
{
	public RaySplasher()
	{
		shootSounds = new List<string> { "raySplasher", "raySplasher", "raySplasher", "warpIn" };
		rateOfFire = 1f;
		index = 21;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 21;
		killFeedIndex = 44;
		weaknessIndex = 20;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			player.character.setShootRaySplasher(isShooting: true);
		}
		else if (player.character.ownedByLocalPlayer)
		{
			player.character.changeState(new RaySplasherChargedState(), forceChange: true);
		}
	}
}
