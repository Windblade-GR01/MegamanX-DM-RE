using System;
using System.Collections.Generic;

namespace MMXOnline;

public class VileBall : Weapon
{
	public float vileAmmoUsage;

	public VileBall(VileBallType vileBallType)
	{
		rateOfFire = 1f;
		index = 115;
		weaponBarBaseIndex = 27;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 15;
		type = (int)vileBallType;
		switch (vileBallType)
		{
		case VileBallType.NoneNapalm:
			displayName = "None(NAPALM)";
			description = new string[2] { "Do not equip a Ball.", "NAPALM will be used instead." };
			killFeedIndex = 126;
			break;
		case VileBallType.NoneFlamethrower:
			displayName = "None(FLAMETHROWER)";
			description = new string[2] { "Do not equip a Ball.", "FLAMETHROWER will be used instead." };
			killFeedIndex = 126;
			break;
		case VileBallType.AirBombs:
			displayName = "Knee Bombs";
			vileAmmoUsage = 8f;
			description = new string[2] { "These bombs split into two", "upon contact with the ground." };
			vileWeight = 3;
			break;
		case VileBallType.StunBalls:
			displayName = "Stun Balls";
			vileAmmoUsage = 5f;
			description = new string[2] { "Unleash a fan of energy balls", "that stun enemies in their tracks." };
			killFeedIndex = 55;
			vileWeight = 3;
			break;
		case VileBallType.PeaceOutRoller:
			displayName = "Peace Out Roller";
			vileAmmoUsage = 16f;
			rateOfFire = 1.25f;
			description = new string[2] { "This electric ball splits into two upon", "upon contact with the ground." };
			killFeedIndex = 80;
			vileWeight = 3;
			break;
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return vileAmmoUsage;
	}

	public override void vileShoot(WeaponIds weaponInput, Character character)
	{
		if (type == -1 || type == 3 || shootTime != 0f)
		{
			return;
		}
		switch (weaponInput)
		{
		case WeaponIds.VileBomb:
			if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.tryUseVileAmmo(vileAmmoUsage))
			{
				character.setVileShootTime(this);
				character.changeState(new AirBombAttack(isNapalm: false), forceChange: true);
			}
			break;
		case WeaponIds.Napalm:
			character.setVileShootTime(this);
			character.changeState(new NapalmAttack(NapalmAttackType.Ball), forceChange: true);
			break;
		case WeaponIds.VileFlamethrower:
			if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.tryUseVileAmmo(vileAmmoUsage))
			{
				character.setVileShootTime(this);
				character.changeState(new AirBombAttack(isNapalm: false), forceChange: true);
			}
			break;
		}
	}
}
