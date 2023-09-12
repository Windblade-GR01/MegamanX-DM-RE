using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class RollingShield : Weapon {
	public RollingShield() {
		index = 3;
		killFeedIndex = 3;
		weaponBarBaseIndex = 3;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 3;
		weaknessIndex = 6;
		shootSounds = new List<string> { "rollingShield", "rollingShield", "rollingShield", "" };
		rateOfFire = 0.75f;
		maxAmmo = 22;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 5;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f || player.character.chargedRollingShieldProj != null) {
			new RollingShieldProj(this, pos, xDir, player, netProjId);
		} else {
			var proj = new RollingShieldProjCharged(this, pos, xDir, player, netProjId);
			if (player.hasPlasma()) {
				proj.releasePlasma = true;
			}
		}
	}
}
