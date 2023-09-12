using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class Boomerang : Weapon {
	public List<BoomerangProj> boomerangsOnField = new List<BoomerangProj>();

	public Boomerang() {
		index = 7;
		killFeedIndex = 7;
		weaponBarBaseIndex = 7;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 7;
		weaknessIndex = 1;
		shootSounds = new List<string> { "boomerang", "boomerang", "boomerang", "buster3" };
		rateOfFire = 0.5f;
		maxAmmo = 28;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 7;
		}
		return 1;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (!base.canShoot(chargeLevel, player)) {
			return false;
		}

		for (int i = boomerangsOnField.Count - 1; i >= 0; i--) {
			if (boomerangsOnField[i].destroyed) {
				boomerangsOnField.RemoveAt(i);
				continue;
			}
		}

		return boomerangsOnField.Count < 4;

	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			boomerangsOnField.Add(new BoomerangProj(this, pos, xDir, player, netProjId));
			return;
		}
		player.setNextActorNetId(netProjId);
		BoomerangProjCharged twin1 = new BoomerangProjCharged(this, pos.addxy(0f, 5f), null, xDir, player, 90f, 1, player.getNextActorNetId(allowNonMainPlayer: true), null);
		BoomerangProjCharged twin2 = new BoomerangProjCharged(this, pos.addxy(5f, 0f), null, xDir, player, 0f, 1, player.getNextActorNetId(allowNonMainPlayer: true), null);
		BoomerangProjCharged twin3 = new BoomerangProjCharged(this, pos.addxy(0f, -5f), null, xDir, player, -90f, 1, player.getNextActorNetId(allowNonMainPlayer: true), null);
		BoomerangProjCharged twin4 = new BoomerangProjCharged(this, pos.addxy(-5f, 0f), null, xDir, player, -180f, 1, player.getNextActorNetId(allowNonMainPlayer: true), null);
		BoomerangProjCharged a = new BoomerangProjCharged(this, pos.addxy(0f, 5f), pos.addxy(0f, 35f), xDir, player, 90f, 0, player.getNextActorNetId(allowNonMainPlayer: true), twin1);
		BoomerangProjCharged b = new BoomerangProjCharged(this, pos.addxy(5f, 0f), pos.addxy(35f, 0f), xDir, player, 0f, 0, player.getNextActorNetId(allowNonMainPlayer: true), twin2);
		BoomerangProjCharged c = new BoomerangProjCharged(this, pos.addxy(0f, -5f), pos.addxy(0f, -35f), xDir, player, -90f, 0, player.getNextActorNetId(allowNonMainPlayer: true), twin3);
		BoomerangProjCharged d = new BoomerangProjCharged(this, pos.addxy(-5f, 0f), pos.addxy(-35f, 0f), xDir, player, -180f, 0, player.getNextActorNetId(allowNonMainPlayer: true), twin4);
		twin1.twin = a;
		twin2.twin = b;
		twin3.twin = c;
		twin4.twin = d;

		if (player.hasPlasma()) {
			if (xDir == 1) {
				twin2.releasePlasma = true;
			}
			if (xDir == -1) {
				twin4.releasePlasma = true;
			}
		}
	}
}
