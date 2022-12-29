namespace MMXOnline;

public class VileLaser : Weapon
{
	public float vileAmmoUsage;

	public VileLaser(VileLaserType vileLaserType)
	{
		type = (int)vileLaserType;
		switch (vileLaserType)
		{
		case VileLaserType.RisingSpecter:
			index = 114;
			displayName = "Rising Specter";
			vileAmmoUsage = 8f;
			description = new string[2] { "It cannot be aimed,", "but its wide shape covers a large area." };
			killFeedIndex = 120;
			break;
		case VileLaserType.NecroBurst:
			index = 113;
			displayName = "Necro Burst";
			vileAmmoUsage = 5f;
			description = new string[2] { "Use up all your energy at once to", "unleash a powerful energy burst." };
			killFeedIndex = 75;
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

	public override void vileShoot(Character character)
	{
		if (character.charState is not InRideArmor) {
			if (type == 1) {
				character.changeState(new NecroBurstAttack(), forceChange: true);
			} else {
				character.changeState(new RisingSpecterState(), forceChange: true);
			}
		} else if (character.charState is InRideArmor raState && character.rideArmor != null) {
			if (type == 1) {
				NecroBurstAttack.shoot(character, true);
				if (character.rideArmor.ownedByLocalPlayer && !character.rideArmor.isNeutral) {
					character.rideArmor.rideDeathAward(null);
				}
				character.rideArmor.explode(raState.isHiding);
				character.rideArmor = null;
			} else if (!raState.isHiding) {
				RisingSpecterState.shoot(character, true);
			}
		}
	}
}
