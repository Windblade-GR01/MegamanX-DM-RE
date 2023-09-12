using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class Tornado : Weapon {
	public Tornado() {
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
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 2;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			new TornadoProj(this, pos, xDir, isStormE: false, player, netProjId);
		} else {
			var proj = new TornadoProjCharged(this, pos, xDir, player, netProjId);
			if (player.hasPlasma()) {
				proj.releasePlasma = true;
			}
		}
	}
}
