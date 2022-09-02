namespace MMXOnline;

public class ZSaber : Weapon
{
	public ZSaber(Player player)
	{
		damager = new Damager(player, 3f, 0, 0.5f);
		index = 63;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 48;
		killFeedIndex = 9;
	}
}
