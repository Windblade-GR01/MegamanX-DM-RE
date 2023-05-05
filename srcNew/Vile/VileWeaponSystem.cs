using System;
using System.Collections.Generic;

namespace MMXOnline;


public class VileWeaponSystem : Weapon {
	public (VileWeaponSystemSub dash, VileWeaponSystemSub shoot, VileWeaponSystemSub special) slots;
	public List<Weapon> extraWeapons = new();

	public VileWeaponSystem(Weapon[] dashWps, Weapon[] shootWps, Weapon[] specialWps) : base() {
		slots.dash = new VileWeaponSystemSub(dashWps, this);
		slots.shoot = new VileWeaponSystemSub(shootWps, this);
		slots.special = new VileWeaponSystemSub(specialWps, this);

		index = (int)NewWeaponIds.VileWeaponSystem;
		weaponSlotIndex = 32;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}

	public override void update() {
		slots.dash.update();
		slots.shoot.update();
		slots.special.update();

		foreach (Weapon weapon in extraWeapons) {
			weapon.update();
		}
	}

	public void setAllWeaponsToCooldown(float cooldown) {
		slots.dash.setAllWeaponsToCooldown(cooldown);
		slots.shoot.setAllWeaponsToCooldown(cooldown);
		slots.special.setAllWeaponsToCooldown(cooldown);
	}

	public void reduceAllWeaponsCooldown(float ammount) {
		slots.dash.reduceAllWeaponsCooldown(ammount);
		slots.shoot.reduceAllWeaponsCooldown(ammount);
		slots.special.reduceAllWeaponsCooldown(ammount);
	}

	public override void vileShoot(Character character) {
		character.vulcanShootThisFrame = false;
		character.vileShootThisFrame = false;

		if (!character.vileShootThisFrame &&
			character.player.input.isHeld("shoot", character.player) &&
			character.chargeTimeEx[1] < 0.75f &&
			(character.isVileMK5 || character.player.weapon is VileWeaponSystem)
		) {
			slots.shoot.weaponSystemShoot(character, "shoot");
		}
		if (!character.vileShootThisFrame &&
			character.player.input.isHeld("special1", character.player) &&
			character.chargeTimeEx[2] < 0.75f
		) {
			slots.special.weaponSystemShoot(character, "special1");
		}
		if (!character.vileShootThisFrame &&
			character.player.input.isHeld("dash", character.player) &&
			character.chargeTimeEx[0] < 0.75f
		) {
			slots.dash.weaponSystemShoot(character, "dash");
		}
	}

	public void extraWeaponShoot(Player player, Character character) {
		foreach (Weapon weapon in extraWeapons) {
			if (weapon.customShootCondition(player, character)) {
				weapon.vileShoot(character);
			}
		}
	}
}

public class VileWeaponSystemSub {
	public (Weapon normal, Weapon foward, Weapon up, Weapon down) weapons;

	public VileWeaponSystem parentSystem;

	public VileWeaponSystemSub(Weapon[] wps, VileWeaponSystem parentSystem) : base() {
		weapons.normal = wps[0];
		weapons.foward = wps[1];
		weapons.up = wps[3];
		weapons.down = wps[2];
		this.parentSystem = parentSystem;
	}

	public void update() {
		weapons.normal?.update();
		weapons.foward?.update();
		weapons.down?.update();
		weapons.up?.update();
	}

	public void weaponSystemShoot(Character character, string button) {
		int yDirPressed = 0;
		if (character.player.input.isHeld("up", character.player)) { yDirPressed--; }
		if (character.player.input.isHeld("down", character.player)) { yDirPressed++; }
		int xDirPressed = 0;
		if (character.xDir == -1 && character.player.input.isHeld("left", character.player)) { xDirPressed++; }
		if (character.xDir == 1 && character.player.input.isHeld("right", character.player)) { xDirPressed++; }

		Weapon targetWeapon = null;

		if (yDirPressed == -1 && weapons.down != null) {
			targetWeapon = weapons.down;
		} else if (yDirPressed == 1 && weapons.up != null) {
			targetWeapon = weapons.up;
		} else if (xDirPressed != 0 && weapons.foward != null) {
			targetWeapon = weapons.foward;
		} else if (weapons.normal != null) {
			targetWeapon = weapons.normal;
		}

		if (targetWeapon != null &&
			targetWeapon.canShoot(0, character.player) &&
			checkShootAble(character, targetWeapon, button)
		) {
			targetWeapon.vileShoot(character);
		}
	}

	public bool checkShootAble(Character character, Weapon weapon, string button) {
		if (weapon.vileShootStyle == 1) {
			return character.player.input.isHeld(button, character.player);
		} else {
			return character.player.input.isPressed(button, character.player);
		}
	}

	public void setAllWeaponsToCooldown(float cooldown) {
		if (weapons.normal != null && weapons.normal.shootTime < cooldown) {
			weapons.normal.shootTime = cooldown;
		}
		if (weapons.foward != null && weapons.foward.shootTime < cooldown) {
			weapons.foward.shootTime = 0.6f;
		}
		if (weapons.up != null && weapons.up.shootTime < cooldown) {
			weapons.up.shootTime = cooldown;
		}
		if (weapons.down != null && weapons.down.shootTime < cooldown) {
			weapons.down.shootTime = cooldown;
		}
	}

	public void reduceAllWeaponsCooldown(float ammount) {
		if (weapons.normal != null) {
			weapons.normal.shootTime -= ammount;
			if (weapons.normal.shootTime < 0) { weapons.normal.shootTime = 0; }
		}
		if (weapons.foward != null) {
			weapons.foward.shootTime -= ammount;
			if (weapons.foward.shootTime < 0) { weapons.foward.shootTime = 0; }
		}
		if (weapons.up != null) {
			weapons.up.shootTime -= ammount;
			if (weapons.up.shootTime < 0) { weapons.up.shootTime = 0; }
		}
		if (weapons.down != null) {
			weapons.down.shootTime -= ammount;
			if (weapons.down.shootTime < 0) { weapons.down.shootTime = 0; }
		}
	}
}

class VileDash : Weapon {
	public string button = "dash";

	public VileDash() {
		displayName = "Dash Module";
		vileWeight = 4;
		description = new string[] {
			"A backpack module that allows Vile",
			"to propel himself at high speeds"
		};
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (player.character != null) {
			if (player.character.charState is WallSlide) {
				return false;
			}
			if (player.character.grounded) {
				return player.character.canDash();
			}
			return player.character.canAirDash();
		}
		return false;
	}

	public override void vileShoot(Character character) {
		if (character.grounded) {
			if (character.canDash()) {
				character.changeState(new Dash(button), forceChange: true);
			}
		} else {
			if (character.canAirDash()) {
				character.changeState(new AirDash(button), forceChange: true);
			}
		}
	}
}

public class CrimsonPhantomWeapon : Weapon {
	public CrimsonPhantomWeapon() {
		displayName = "Crimson Phantom";
		vileWeight = 0;
		description = new string[] {
			"Allows Vile to travel a set distance,",
			"forward or backward instantaneously"
		};
		rateOfFire = 1.5f;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (shootTime > 0) {
			return false;
		}
		return true;
	}

	public override void vileShoot(Character character) {
		character.changeState(new CrimsonPhantomState(this, character.grounded), forceChange: true);
	}

	public override bool customShootCondition(Player player, Actor actor) {
		if (shootTime <= 0 && player.input.isPressed("weaponleft", player)) {
			return true;
		}
		return false;
	}
}

public class VileGrabWeapon : Weapon {
	public VileGrabWeapon() {
		displayName = "VileGrabWeapon";
		vileWeight = 0;
		description = new string[] {
			"",
			""
		};
		rateOfFire = 1;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (shootTime > 0) {
			return false;
		}
		if (player.character != null) {
			if (player.character.grounded) {
				return player.character.canDash();
			}
			return player.character.canAirDash();
		}
		return false;
	}

	public override void vileShoot(Character character) {
		//character.changeState(new CrimsonPhantomState(this, character.grounded), forceChange: true);
	}

	public override bool customShootCondition(Player player, Actor actor) {
		if (player.input.isPressed("weaponright", player) && canShoot(0, player)) {
			return true;
		}
		return false;
	}
}

public static class VileWeaponData {
	public static readonly float shootTime = 14f/60f;

	public static readonly float minPunchTime = 16f/60f;

	public static readonly float maxPunchTime = 32f/60f;
}