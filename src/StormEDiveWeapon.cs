namespace MMXOnline;

public class StormEDiveWeapon : Weapon
{
	public StormEDiveWeapon(Player player)
	{
		damager = new Damager(player, 3f, 13, 0.5f);
		index = 170;
		killFeedIndex = 99;
	}
}
