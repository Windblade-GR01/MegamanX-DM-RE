namespace MMXOnline;

public class Raijingeki2Weapon : Weapon
{
	public Raijingeki2Weapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 66;
		weaponBarBaseIndex = 40;
		killFeedIndex = 35;
	}
}
