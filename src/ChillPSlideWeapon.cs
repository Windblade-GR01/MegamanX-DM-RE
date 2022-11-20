namespace MMXOnline;

public class ChillPSlideWeapon : Weapon
{
	public ChillPSlideWeapon(Player player)
	{
		index = 142;
		killFeedIndex = 93;
		damager = new Damager(player, 3f, 26, 0.75f);
	}
}
