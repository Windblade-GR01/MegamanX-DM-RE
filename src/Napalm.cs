using System;
using System.Collections.Generic;

namespace MMXOnline;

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
			vileAmmoUsage = 8f;
			rateOfFire = 2f;
			description = new string[2] { "This napalm sports a wide horizontal", "range but cannot attack upward." };
			vileWeight = 3;
			break;
		}
		if (napalmType == NapalmType.FireGrenade)
		{
			displayName = "Fire Grenade";
			vileAmmoUsage = 16f;
			rateOfFire = 4f;
			description = new string[2] { "This napalm travels along the", "ground, laying a path of fire." };
			killFeedIndex = 54;
			vileWeight = 3;
		}
		if (napalmType == NapalmType.SplashHit)
		{
			displayName = "Splash Hit";
			vileAmmoUsage = 16f;
			rateOfFire = 3f;
			description = new string[2] { "This napalm can attack foes above,", "but has a narrow horizontal range." };
			killFeedIndex = 79;
			vileWeight = 3;
		}
	}

	public override void vileShoot(WeaponIds weaponInput, Character character)
	{
		if (type == -1 || type == 3 || shootTime != 0f)
		{
			return;
		}
		switch (weaponInput)
		{
		case WeaponIds.Napalm:
			if (character.tryUseVileAmmo(vileAmmoUsage))
			{
				character.changeState(new NapalmAttack(NapalmAttackType.Napalm), forceChange: true);
			}
			break;
		case WeaponIds.VileFlamethrower:
			if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.tryUseVileAmmo(vileAmmoUsage))
			{
				character.setVileShootTime(this);
				character.changeState(new AirBombAttack(isNapalm: true), forceChange: true);
			}
			break;
		case WeaponIds.VileBomb:
			if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.player.vileAmmo >= vileAmmoUsage)
			{
				character.setVileShootTime(this);
				character.changeState(new AirBombAttack(isNapalm: true), forceChange: true);
			}
			break;
		}
	}
}
