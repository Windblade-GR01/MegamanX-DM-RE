using System;
using System.Collections.Generic;

namespace MMXOnline;

// Tag: Vile weapon.
public class Napalm : Weapon
{
	public float vileAmmoUsage;

	public Napalm(NapalmType napalmType)
	{
		index = 117;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 30;
		type = (int)napalmType;
		switch (napalmType)
		{
		case NapalmType.NoneBall:
			displayName = "None(BALL)";
			description = new string[2] { "Do not equip a Napalm.", "BALL will be used instead." };
			killFeedIndex = 126;
			break;
		case NapalmType.NoneFlamethrower:
			displayName = "None(FLAMETHROWER)";
			description = new string[2] { "Do not equip a Napalm.", "FLAMETHROWER will be used instead." };
			killFeedIndex = 126;
			break;
		case NapalmType.RumblingBang:
			displayName = "Rumbling Bang";
			vileAmmoUsage = 10f;
			rateOfFire = 2f;
			description = new string[2] { "This napalm sports a wide horizontal", "range but cannot attack upward." };
			vileWeight = 2;
			break;
		}
		if (napalmType == NapalmType.FireGrenade)
		{
			displayName = "Flame Round";
			vileAmmoUsage = 12f;
			rateOfFire = 2.5f;
			description = new string[2] { "This napalm travels along the", "ground, laying a path of fire." };
			killFeedIndex = 54;
			vileWeight = 3;
		}
		if (napalmType == NapalmType.SplashHit)
		{
			displayName = "Splash Hit";
			vileAmmoUsage = 10f;
			rateOfFire = 2.2f;
			description = new string[2] { "This napalm can attack foes above,", "but has a narrow horizontal range." };
			killFeedIndex = 79;
			vileWeight = 3;
		}
	}

	public override void vileShoot(Character character)
	{
		if (type == -1 ||
			type >= 3 ||
			shootTime != 0f ||
			character.sharedNapalmCooldown > 0 ||
			!character.tryUseVileAmmo(vileAmmoUsage)
		) {
			return;
		}
		character.setVileShootTime(this);
		character.vileShootThisFrame = true;
		character.changeState(new NapalmAttack(this), forceChange: true);
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		if (type == 0) {
			var proj = new NapalmGrenadeProj(
				this, character.pos, character.xDir,
				character.player, character.player.getNextActorNetId(), rpc: true
			);
		} else if (type == 1) {
			var proj = new MK2NapalmGrenadeProj(
				this, character.pos, character.xDir,
				character.player, character.player.getNextActorNetId(), null, rpc: true
			);
		} else if (type == 2) {
			var proj = new SplashHitGrenadeProj(
				this, character.pos, character.xDir,
				character.player, character.player.getNextActorNetId(), rpc: true
			);
		}
		character.setVileShootTime(this, 1.4f);
		character.sharedNapalmCooldown = character.sharedNapalmMaxCooldown / 2f;
	}
}
