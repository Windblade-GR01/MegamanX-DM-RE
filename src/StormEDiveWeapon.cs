namespace MMXOnline;

public class StormEDiveWeapon : Weapon
{
	public StormEDiveWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		index = 159;
		killFeedIndex = 99;
	}
}
