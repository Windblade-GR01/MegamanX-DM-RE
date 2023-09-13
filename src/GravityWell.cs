using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class GravityWell : Weapon {
	public GravityWell() {
		shootSounds = new List<string> { "buster", "buster", "buster", "warpIn" };
		rateOfFire = 1;
		index = 22;
		weaponBarBaseIndex = 22;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 22;
		killFeedIndex = 45;
		weaknessIndex = 21;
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
			GravityWellProj proj = new GravityWellProj(this, pos, xDir, player, netProjId);
			if (player.character.ownedByLocalPlayer) {
				player.character.gravityWell = proj;
			}
		} else if (player.character.ownedByLocalPlayer) {
			player.character.changeState(new GravityWellChargedState(), forceChange: true);
			if (player.hasPlasma() && player.ownedByLocalPlayer) {
				if (player.character != null) {
					pos = player.character.pos.addxy(0, -40);
				}
				new BusterForcePlasmaHit(5, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
			}
		}
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (chargeLevel >= 3 || (player != null && player.character?.stockedCharge > 0)) {
			if (base.canShoot(chargeLevel, player)) {
				if (player?.character?.chargedGravityWell != null) {
					return player.character.chargedGravityWell.destroyed;
				}
				return true;
			}
			return false;
		}
		if (base.canShoot(chargeLevel, player)) {
			if (player?.character?.gravityWell != null) {
				return player.character.gravityWell.destroyed;
			}
			return true;
		}
		return false;
	}
}
