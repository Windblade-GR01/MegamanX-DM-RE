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
			moduleId = (int)VileModuleIds.RisingSpecter;
			break;
		case VileLaserType.NecroBurst:
			index = 121;
			displayName = "Necro Burst";
			vileAmmoUsage = 5f;
			description = new string[2] { "Use up all your energy at once to", "unleash a powerful energy burst." };
			killFeedIndex = 75;
			vileWeight = 2;
			moduleId = (int)VileModuleIds.NecroBurst;
			break;
		case VileLaserType.StraightNightmare:
			index = 124;
			displayName = "Straight Nightmare";
			vileAmmoUsage = 8f;
			description = new string[2] { "Though slow, this laser can burn", "through multiple enemies in a row." };
			killFeedIndex = 171;
			vileWeight = 3;
			moduleId = (int)VileModuleIds.StraightNightmare;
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
		if (character.charState is not InRideArmor) {
			if (type == 1) {
				character.changeState(new NecroBurstAttack(this, character.grounded), forceChange: true);
			}
			else if (type == 0)
			{
				character.changeState(new RisingSpecterState(this, character.grounded), forceChange: true);
			}
			else if (type == 2)
			{
				character.changeState(new StraightNightmareAttack(this, character.grounded), forceChange: true);
			}
		}
		else if (character.charState is InRideArmor raState && character.rideArmor != null) {
			if (type == 1) {
				NecroBurstAttack.shoot(character, this, true);
				if (character.rideArmor.ownedByLocalPlayer && !character.rideArmor.isNeutral) {
					character.rideArmor.rideDeathAward(null);
				}
				character.rideArmor.explode(raState.isHiding);
				character.rideArmor = null;
			} else if (!raState.isHiding) {
				if (type == 0) {
					RisingSpecterState.shoot(character, this, true);
				} else if (type == 2) {
					StraightNightmareAttack.shoot(character, this, true);
				}
			}
		}
	}
}
