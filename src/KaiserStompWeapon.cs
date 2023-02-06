namespace MMXOnline;

public class KaiserStompWeapon : Weapon
{
	public KaiserStompWeapon(Player player)
	{
		index = 212;
		killFeedIndex = 163;
		damager = new Damager(player, 12f, 26, 1f);
	}
}
