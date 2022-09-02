namespace MMXOnline;

public class Headbutt : Weapon
{
	public Headbutt(Player player)
	{
		damager = new Damager(player, 2f, 13, 0.5f);
		index = 31;
		killFeedIndex = 64;
	}
}
