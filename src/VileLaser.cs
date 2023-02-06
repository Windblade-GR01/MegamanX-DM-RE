namespace MMXOnline;

public class VileLaser : Weapon
{
	public float vileAmmoUsage;

	public VileLaser(VileLaserType vileLaserType)
	{
		index = 119;
		type = (int)vileLaserType;
		switch (vileLaserType)
		{
		case VileLaserType.None:
			displayName = "None";
			description = new string[1] { "Do not equip a Laser." };
			killFeedIndex = 126;
			break;
		case VileLaserType.RisingSpecter:
			index = 122;
			displayName = "Rising Specter";
			vileAmmoUsage = 8f;
			description = new string[2] { "It cannot be aimed,", "but its wide shape covers a large area." };
			killFeedIndex = 120;
			vileWeight = 3;
			break;
		case VileLaserType.NecroBurst:
			index = 121;
			displayName = "Necro Burst";
			vileAmmoUsage = 5f;
			description = new string[2] { "Use up all your energy at once to", "unleash a powerful energy burst." };
			killFeedIndex = 75;
			vileWeight = 3;
			break;
		case VileLaserType.StraightNightmare:
			index = 124;
			displayName = "Straight Nightmare";
			vileAmmoUsage = 8f;
			description = new string[2] { "Though slow, this laser can burn", "through multiple enemies in a row." };
			killFeedIndex = 171;
			vileWeight = 3;
			break;
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (type == 1)
		{
			return 32f;
		}
		return 24f;
	}

	public override void vileShoot(WeaponIds weaponInput, Character character)
	{
		if (type == 1 && character.charState is InRideArmor inRideArmor)
		{
			NecroBurstAttack.shoot(character);
			character.rideArmor.explode(inRideArmor.isHiding);
		}
		else if (type == 1)
		{
			character.changeState(new NecroBurstAttack(character.grounded), forceChange: true);
		}
		else if (type == 0)
		{
			character.changeState(new RisingSpecterState(character.grounded), forceChange: true);
		}
		else if (type == 2)
		{
			character.changeState(new StraightNightmareAttack(character.grounded), forceChange: true);
		}
	}
}
