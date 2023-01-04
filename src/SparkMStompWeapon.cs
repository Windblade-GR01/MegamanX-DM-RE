namespace MMXOnline;

public class SparkMStompWeapon : Weapon
{
	public SparkMStompWeapon(Player player)
	{
		index = 151;
		killFeedIndex = 94;
		damager = new Damager(player, 4f, 26, 0.5f);
	}
}
