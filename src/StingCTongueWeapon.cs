namespace MMXOnline;

public class StingCTongueWeapon : Weapon
{
	public StingCTongueWeapon(Player player)
	{
		damager = new Damager(player, 3f, 13, 0.5f);
		index = 167;
		killFeedIndex = 98;
	}
}
