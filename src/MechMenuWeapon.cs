namespace MMXOnline;

public class MechMenuWeapon : Weapon
{
	public bool isMenuOpened;

	public const int weight = 16;

	public MechMenuWeapon(VileMechMenuType type)
	{
		index = 94;
		weaponSlotIndex = 46;
		base.type = (int)type;
		switch (type)
		{
		case VileMechMenuType.None:
			displayName = "None";
			description = new string[1] { "Do not equip Ride Armors." };
			killFeedIndex = 126;
			break;
		case VileMechMenuType.All:
			displayName = "All";
			description = new string[2] { "Vile has all 4 Ride Armors available", "to call down on the battlefield." };
			killFeedIndex = 178;
			break;
		}
	}

	public override bool canShoot(int chargeLevel, Player player) {
		return false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}
}