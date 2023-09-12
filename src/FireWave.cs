using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class FireWave : Weapon {
	public FireWave() {
		index = 4;
		killFeedIndex = 4;
		weaponBarBaseIndex = 4;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 4;
		weaknessIndex = 5;
		shootSounds = new List<string> { "fireWave", "fireWave", "fireWave", "fireWave" };
		rateOfFire = 0.06f;
		isStream = true;
		switchCooldown = 0.25f;
		maxAmmo = 192;
		ammo = maxAmmo;
		allowSmallBar = true;
		ammoDisplayScale = 8;
		ammoDisplayScaleSmall = 12;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 48;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (player.character == null) {
			return;
		}
		if (!player.character.isUnderwater()) {
			if (chargeLevel < 3f) {
				new FireWaveProj(this, pos, xDir, player, netProjId).vel.inc(player.character.vel.times(-0.5f));
			} else {
				var proj = new FireWaveProjChargedStart(this, pos, xDir, player, netProjId);
				if (player.hasPlasma()) {
					proj.releasePlasma = true;
				}
			}
		} else {
			if (chargeLevel < 3f) {
				new FireWaveWaterProj(
					this, pos, xDir, player, netProjId
				).vel.inc(
					player.character.vel.times(-0.6f)
				);
			} else {
				new FireWaveWaterChargedProj(
					this, pos, xDir, player, netProjId
				);
			}
		}
	}
}
