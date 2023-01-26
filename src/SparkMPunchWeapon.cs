namespace MMXOnline;

public class SparkMPunchWeapon : Weapon
{
	public SparkMPunchWeapon(Player player)
	{
		index = 151;
		killFeedIndex = 94;
		damager = new Damager(player, 4f, 26, 0.75f);
	}
}
