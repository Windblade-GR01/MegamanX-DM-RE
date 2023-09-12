using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class Sting : Weapon {
	public Sting() {
		index = 2;
		killFeedIndex = 2;
		weaponBarBaseIndex = 2;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 2;
		weaknessIndex = 7;
		shootSounds = new List<string> { "csting", "csting", "csting", "csting" };
		rateOfFire = 0.85f;
		maxAmmo = 26;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 3;
		}
		return chargeLevel+1;
	}

	public float getAltAmmoUsage(int chargeLevel) {
		return chargeLevel+2;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (!player.ownedByLocalPlayer) {
			return;
		}
		if (chargeLevel >= 3f &&
			player.input.isHeld(Control.Up, player) &&
			!player.character.isInvisibleBS.getValue()
		) {
			addAmmo(-3, player);
			player.character.stingChargeTime = 3;
			if (player.hasPlasma() && player.ownedByLocalPlayer) {
				new BusterForcePlasmaHit(2, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
			}
			return;
		} else {
			var proj = new StingProj(this, pos, xDir, player, 0, netProjId, chargeLv: (int)chargeLevel, rpc: true);
			if (player.hasPlasma() && chargeLevel >= 3) {
				proj.releasePlasma = true;
			}
		}
	}
}
