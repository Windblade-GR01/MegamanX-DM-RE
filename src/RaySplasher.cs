using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class RaySplasher : Weapon {
	public RaySplasher() {
		shootSounds = new List<string> { "raySplasher", "raySplasher", "raySplasher", "warpIn" };
		rateOfFire = 1f;
		index = 21;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 21;
		killFeedIndex = 44;
		weaknessIndex = 20;
		maxAmmo = 16;
		ammo = maxAmmo;
		allowSmallBar = false;
		forceDefaultXShot = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 4;
		}
		return 2;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			player.character.setShootRaySplasher(isShooting: true);
		} else if (player.character.ownedByLocalPlayer) {
			player.character.changeState(new RaySplasherChargedState(), forceChange: true);
			if (player.hasPlasma() && player.ownedByLocalPlayer) {
				if (player.character != null) {
					pos = player.character.pos.addxy(0, -40);
				}
				new BusterForcePlasmaHit(4, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
			}
		}
	}
}
