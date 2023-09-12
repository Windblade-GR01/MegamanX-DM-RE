using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class SonicSlicer : Weapon {
	public SonicSlicer() {
		shootSounds = new List<string> { "sonicSlicer", "sonicSlicer", "sonicSlicer", "sonicSlicerCharged" };
		rateOfFire = 0.85f;
		index = 13;
		weaponBarBaseIndex = 13;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 13;
		killFeedIndex = 24;
		weaknessIndex = 9;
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
			new SonicSlicerStart(this, pos, xDir, player, netProjId);
			return;
		}
		new Anim(pos, "sonicslicer_charge_start", xDir, null, destroyOnEnd: true);
		player.setNextActorNetId(netProjId);
		new SonicSlicerProjCharged(this, pos, 0, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 1, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 2, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 3, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 4, player, player.getNextActorNetId(allowNonMainPlayer: true));

		if (player.hasPlasma() && player.ownedByLocalPlayer) {
			new BusterForcePlasmaHit(3, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
		}
	}
}
