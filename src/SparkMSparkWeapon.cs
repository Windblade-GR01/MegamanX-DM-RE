namespace MMXOnline;

public class SparkMSparkWeapon : Weapon
{
	public SparkMSparkWeapon(Player player)
	{
		index = 145;
		killFeedIndex = 94;
		damager = new Damager(player, 4f, 26, 0.5f);
	}
}
