namespace MMXOnline;

public class ChillPSlideWeapon : Weapon
{
	public ChillPSlideWeapon(Player player)
	{
		index = 125;
		killFeedIndex = 93;
		damager = new Damager(player, 3f, 26, 0.5f);
	}
}
