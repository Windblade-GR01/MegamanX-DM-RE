using System.Collections.Generic;

namespace MMXOnline;

public class Sting : Weapon
{
	public Sting()
	{
		index = 2;
		killFeedIndex = 2;
		weaponBarBaseIndex = 2;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 2;
		weaknessIndex = 7;
		shootSounds = new List<string> { "cstingX1", "cstingX1", "cstingX1", "stingCharge" };
		rateOfFire = 0.75f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new StingProj(this, pos, xDir, player, 0, netProjId);
		}
		else
		{
			player.character.stingChargeTime = 8f;
		}
	}
}
