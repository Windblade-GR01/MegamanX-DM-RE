using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class SpinningBlade : Weapon {
	public SpinningBlade() {
		shootSounds = new List<string> { "", "", "", "spinningBladeCharged" };
		rateOfFire = 1.25f;
		index = 20;
		weaponBarBaseIndex = 20;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 20;
		killFeedIndex = 43;
		weaknessIndex = 19;
		maxAmmo = 16;
		ammo = maxAmmo;
		allowSmallBar = false;
		forceDefaultXShot = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 4;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			player.setNextActorNetId(netProjId);
			new SpinningBladeProj(this, pos, xDir, 0, player, player.getNextActorNetId(allowNonMainPlayer: true));
			new SpinningBladeProj(this, pos, xDir, 1, player, player.getNextActorNetId(allowNonMainPlayer: true));
		} else if (player.character != null) {
			SpinningBladeProjCharged csb = new SpinningBladeProjCharged(this, pos, xDir, player, netProjId);
			if (player.character.ownedByLocalPlayer) {
				player.character.chargedSpinningBlade = csb;
			}
			if (player.hasPlasma()) {
				csb.releasePlasma = true;
			}
		}
	}
}
