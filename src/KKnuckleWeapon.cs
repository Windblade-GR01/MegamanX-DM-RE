namespace MMXOnline;

public class KKnuckleWeapon : Weapon
{
	public KKnuckleWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.25f);
		index = 88;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 120;
		killFeedIndex = 106;
		type = 1;
		displayName = "K-Knuckle";
		description = new string[1] { "Use your fists to teach foes a lesson." };
	}
}
