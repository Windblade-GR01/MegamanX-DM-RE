using System.Collections.Generic;

namespace MMXOnline;

public class Tornado : Weapon
{
	public Tornado()
	{
		index = 5;
		killFeedIndex = 5;
		weaponBarBaseIndex = 5;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 5;
		weaknessIndex = 2;
		shootSounds = new List<string> { "tornado", "tornado", "tornado", "buster3" };
		rateOfFire = 1.15f;
		switchCooldown = 0.5f;
		maxAmmo = 10;
		ammo = maxAmmo;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 2.5f;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new TornadoProj(this, pos, xDir, isStormE: false, player, netProjId);
		}
		else
		{
			new TornadoProjCharged(this, pos, xDir, player, netProjId);
		}
	}
}
