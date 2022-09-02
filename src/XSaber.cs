namespace MMXOnline;

public class XSaber : Weapon
{
	public XSaber(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.25f);
		index = 27;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 66;
	}
}
