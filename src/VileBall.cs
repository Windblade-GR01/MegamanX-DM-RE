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
		case VileBallType.None:
			displayName = "None";
			description = new string[1] { "Do not equip a Ball." };
			killFeedIndex = 126;
			break;
		case VileBallType.AirBombs:
			displayName = "Air Bombs";
			vileAmmoUsage = 8f;
			description = new string[2] { "Three energy bombs split into two", "upon contact with the ground." };
			vileWeight = 3;
			break;
		case VileBallType.StunBalls:
			displayName = "Stun Balls";
			vileAmmoUsage = 5f;
			description = new string[2] { "Unleash a fan of energy balls", "that stun enemies in their tracks." };
			killFeedIndex = 55;
			vileWeight = 2;
			break;
		case VileBallType.PeaceOutRoller:
			rateOfFire = 1.75f;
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

	public override void vileShoot(Character character)
	{
		if (shootTime == 0f && Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.tryUseVileAmmo(vileAmmoUsage))
		{
			character.setVileShootTime(this);
			character.changeState(new AirBombAttack(), forceChange: true);
		}
	}
}
