using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class FrostShield : Weapon {
	public FrostShield() {
		shootSounds = new List<string> { "frostShield", "frostShield", "frostShield", "frostShieldCharged" };
		rateOfFire = 1f;
		index = 23;
		weaponBarBaseIndex = 23;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 23;
		killFeedIndex = 46;
		weaknessIndex = 18;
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
			new FrostShieldProj(this, pos, xDir, player, netProjId);
			int yDir = 0;
			if (player.input.isHeld("down", player)) {
				yDir = 1;
			} else if (player.input.isHeld("up", player)) {
				yDir = -1;
			}
			return;
		} else if (!player.character.ownedByLocalPlayer) {
			return;
		}
		Character character = player.character;
		if (character != null && player.input.isHeld("up", player)) {
			new FrostShieldProjPlatform(this, pos, xDir, player, netProjId, true);
			if (player.hasPlasma() && player.ownedByLocalPlayer) {
				new BusterForcePlasmaHit(2, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
			}
			return;
		}
		FrostShieldProjCharged cfs = new FrostShieldProjCharged(this, pos, xDir, player, netProjId, true);
		if (player.hasPlasma()) {
			cfs.releasePlasma = true;
		}
		if (player.character.ownedByLocalPlayer) {
			player.character.chargedFrostShield = cfs;
		}
	}
}
