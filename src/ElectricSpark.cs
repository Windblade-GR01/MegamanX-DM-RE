using System.Collections.Generic;

namespace MMXOnline;

public class ElectricSpark : Weapon
{
	public ElectricSpark()
	{
		index = 6;
		killFeedIndex = 6;
		weaponBarBaseIndex = 6;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 6;
		weaknessIndex = 8;
		shootSounds = new List<string> { "electricSpark", "electricSpark", "electricSpark", "electricSpark" };
		rateOfFire = 0.5f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new ElectricSparkProj(this, pos, xDir, player, 0, netProjId);
		}
		else
		{
			new ElectricSparkProjChargedStart(this, pos, xDir, player, netProjId);
		}
	}

    public override float getAmmoUsage(int chargeLevel) {
        
		if (chargeLevel != 3) return 1.5f;
		else return 8;
    }

	/*public override bool canShoot(int chargeLevel, Player player)
	{
		if (chargeLevel >= 3)
		{
			if (ammo >= 4) return true;
			else return false;
		}

		if (ammo > 0) return true;
		else return false;
	} */
}
