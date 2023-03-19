using System.Collections.Generic;

namespace MMXOnline;

public class SilkShot : Weapon
{
	public SilkShot()
	{
		shootSounds = new List<string> { "silkShot", "silkShot", "silkShot", "silkShotCharged" };
		rateOfFire = 0.55f;
		index = 11;
		weaponBarBaseIndex = 11;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 11;
		killFeedIndex = 20 + (index - 9);
		weaknessIndex = 16;
	}
    public override float getAmmoUsage(int chargeLevel)
{
    if (chargeLevel < 3)
    {
        return 2f;
    }
    return base.getAmmoUsage(chargeLevel);
}
	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new SilkShotProj(this, pos, xDir, player, netProjId);
		}
		else
		{
			new SilkShotProjCharged(this, pos, xDir, player, netProjId);
		}
	}
}
