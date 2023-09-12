using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

// TAG: X Weapon
public class CrystalHunter : Weapon {
	public CrystalHunter() {
		shootSounds = new List<string> { "crystalHunter", "crystalHunter", "crystalHunter", "crystalHunterCharged" };
		rateOfFire = 1.25f; // Changes to this are pointless as it has a per-character cooldown.
		index = 9;
		weaponBarBaseIndex = 9;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 9;
		killFeedIndex = 20;
		weaknessIndex = 15;
		switchCooldown = 0.5f;
		maxAmmo = 20;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 4;
		}
		return 2;
	}


	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			if (player.input.isHeld("up", player)) {
				pos = pos.addxy(5, -10);
			}
			new CrystalHunterProj(this, pos, xDir, player, 0, netProjId);
		} else {
			int amount = Global.level.chargedCrystalHunters.Count((CrystalHunterCharged c) => c.owner == player);
			if (amount >= 2) {
				for (int i = Global.level.chargedCrystalHunters.Count - 2; i >= 0; i--) {
					CrystalHunterCharged cch = Global.level.chargedCrystalHunters[i];
					if (cch.owner == player) {
						cch.destroySelf();
						amount--;
						if (amount < 2) {
							break;
						}
					}
				}
			}
			var cHunterCharge = new CrystalHunterCharged(pos, player, netProjId, player.ownedByLocalPlayer);
			if (player.hasPlasma() && player.ownedByLocalPlayer) {
				var plasma = new BusterForcePlasmaHit(
					1, this, pos, xDir, player, player.getNextActorNetId(), rpc: true
				);
				cHunterCharge.followActor = plasma;
			}
		}
	}
}
