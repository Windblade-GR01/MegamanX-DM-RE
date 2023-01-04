namespace MMXOnline;

public class ZeroShoryukenWeapon : Weapon
{
	public ZeroShoryukenWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		index = 90;
		type = 3;
		killFeedIndex = 113;
	}
}
