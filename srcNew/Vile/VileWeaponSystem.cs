using System;

namespace MMXOnline;

public class VileWeaponSystem : Weapon {
	public (Weapon normal, Weapon foward, Weapon up, Weapon down) weapons;

	public VileWeaponSystem(Weapon[] wps) : base() {
		rateOfFire = 0f;
		weapons.normal = wps[0];
		weapons.foward = wps[1];
		weapons.up = wps[2];
		weapons.down = wps[3];
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}

	public override void update() {
		weapons.normal?.update();
		weapons.foward?.update();
		weapons.down?.update();
		weapons.up?.update();
	}

	public override void vileShoot(Character character) {
		int yDirPressed = 0;
		if (character.player.input.isHeld("up", character.player)) { yDirPressed--; }
		if (character.player.input.isHeld("down", character.player)) { yDirPressed++; }
		int xDirPressed = 0;
		if (character.xDir == -1 && character.player.input.isHeld("left", character.player)) { xDirPressed++; }
		if (character.xDir == 1 && character.player.input.isHeld("right", character.player)) { xDirPressed++; }

		if (yDirPressed == -1 && weapons.down != null) {
			weapons.down.vileShoot(character);
		} else if (yDirPressed == 1 && weapons.up != null) {
			weapons.up.vileShoot(character);
		} else if (yDirPressed == 1 && weapons.foward != null) {
			weapons.foward.vileShoot(character);
		} else if (weapons.normal != null) {
			weapons.normal.vileShoot(character);
		}
	}
}