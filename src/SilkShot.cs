using System.Collections.Generic;

namespace MMXOnline;

public class SilkShot : Weapon
{
	public SilkShot()
	{
		shootSounds = new List<string> { "silkShot", "silkShot", "silkShot", "silkShotCharged" };
		rateOfFire = 0.75f;
		index = 11;
		weaponBarBaseIndex = 11;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 11;
		killFeedIndex = 20 + (index - 9);
		weaknessIndex = 16;
		maxAmmo = 22;
		ammo = maxAmmo;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 5;
		}
		return 1;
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
