namespace MMXOnline;

public class XSaber : Weapon
{
	public XSaber(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.25f);
		index = 27;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 66;
	}
}
