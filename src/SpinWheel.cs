using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class SpinWheel : Weapon {
	public SpinWheel() {
		shootSounds = new List<string> { "spinWheel", "spinWheel", "spinWheel", "spinWheelCharged" };
		rateOfFire = 1f;
		index = 12;
		weaponBarBaseIndex = 12;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 12;
		killFeedIndex = 20 + (index - 9);
		weaknessIndex = 14;
		maxAmmo = 16;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 4;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			new SpinWheelProj(this, pos, xDir, player, netProjId);
		} else {
			new SpinWheelProjChargedStart(this, pos, xDir, player, netProjId);
			if (player.hasPlasma() && player.ownedByLocalPlayer) {
				new BusterForcePlasmaHit(2, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
			}
		}
	}
}
