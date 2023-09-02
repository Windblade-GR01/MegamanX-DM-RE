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
		shootSounds = new List<string> { "csting", "csting", "csting", "stingCharge" };
		rateOfFire = 0.85f;
		maxAmmo = 16;
		ammo = maxAmmo;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 4;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel == 3f && player.input.isHeld(Control.Up, player))
		{
			addAmmo(-5, player);
			player.character.stingChargeTime = 8f;
		}
		
		else if (chargeLevel == 1) new StingProjLvl2 (this, pos, xDir, player, 0, netProjId);

		else if (chargeLevel == 2) new StingProjLvl3 (this, pos, xDir, player, 0, netProjId);

		else new StingProj (this, pos, xDir, player, 0, netProjId);
		
	}
}
