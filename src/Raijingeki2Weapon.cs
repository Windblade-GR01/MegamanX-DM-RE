namespace MMXOnline;

public class Raijingeki2Weapon : Weapon
{
	public Raijingeki2Weapon(Player player)
	{
		damager = new Damager(player, 2f, 26, 0.06f);
		index = 68;
		weaponBarBaseIndex = 40;
		killFeedIndex = 35;
	}
}
