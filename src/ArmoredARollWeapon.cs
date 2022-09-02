namespace MMXOnline;

public class ArmoredARollWeapon : Weapon
{
	public ArmoredARollWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		index = 129;
		killFeedIndex = 95;
	}
}
