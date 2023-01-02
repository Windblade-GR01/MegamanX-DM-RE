namespace MMXOnline;

public class ZSaber : Weapon
{
	public ZSaber(Player player)
	{
		damager = new Damager(player, 3f, 0, 0.5f);
		index = 65;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 48;
		killFeedIndex = 9;
		type = 0;
		displayName = "Z-Saber";
		description = new string[1] { "Zero's trusty beam saber." };
	}
}
