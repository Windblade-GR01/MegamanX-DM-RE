namespace MMXOnline;

public class StingCTongueWeapon : Weapon
{
	public StingCTongueWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		index = 167;
		killFeedIndex = 98;
	}
}
