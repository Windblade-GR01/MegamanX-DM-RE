namespace MMXOnline;

public class Shingetsurin : Weapon
{
	public Shingetsurin(Player player)
	{
		index = 81;
		killFeedIndex = 85;
		damager = new Damager(player, 4f, 26, 0.5f);
	}
}
