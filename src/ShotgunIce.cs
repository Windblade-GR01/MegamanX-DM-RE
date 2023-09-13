using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class ShotgunIce : Weapon {
	public ShotgunIce() {
		index = 8;
		killFeedIndex = 8;
		weaponBarBaseIndex = 8;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 8;
		weaknessIndex = 4;
		shootSounds = new List<string> { "buster", "buster", "buster", "icyWind" };
		rateOfFire = 0.5f;
		maxAmmo = 32;
		ammo = maxAmmo;
		allowSmallBar = false;
		forceDefaultXShot = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 6;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			new ShotgunIceProj(this, pos, xDir, player, 0, netProjId);
			return;
		}
		Point newPos = pos.addxy(xDir * 25, 0f);
		newPos.y = player.character.pos.y;
		player.character.shotgunIceChargeTime = 1.5f;
		new ShotgunIceProjSled(this, newPos, xDir, player, netProjId);
		if (player.hasPlasma() && player.ownedByLocalPlayer) {
			new BusterForcePlasmaHit(0, this, pos, xDir, player, player.getNextActorNetId(), rpc: true);
		}
	}
}
