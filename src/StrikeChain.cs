using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class StrikeChain : Weapon {
	public StrikeChain() {
		shootSounds = new List<string> { "strikeChain", "strikeChain", "strikeChain", "strikeChainCharged" };
		rateOfFire = 1.25f;
		index = 14;
		weaponBarBaseIndex = 14;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 14;
		killFeedIndex = 20 + (index - 9);
		weaknessIndex = 13;
		switchCooldown = 0f;
		maxAmmo = 22;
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
		if (player.ownedByLocalPlayer) {
			int upOrDown = 0;
			if (player.input.isHeld("up", player)) {
				upOrDown = -1;
			} else if (player.input.isHeld("down", player) && ((!player.input.isHeld("left", player) && !player.input.isHeld("right", player)) || !player.character.grounded)) {
				upOrDown = 1;
			}
			if (chargeLevel != 3f) {
				new StrikeChainProj(this, pos, xDir, 0, upOrDown, player, netProjId, rpc: true);
			} else {
				var proj = new StrikeChainProj(this, pos, xDir, 1, upOrDown, player, netProjId, rpc: true);
				if (player.hasPlasma()) {
					proj.releasePlasma = true;
				}
			}
		}
	}
}
