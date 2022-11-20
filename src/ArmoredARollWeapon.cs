namespace MMXOnline;

public class ArmoredARollWeapon : Weapon
{
	public ArmoredARollWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.75f);
		index = 146;
		killFeedIndex = 95;
	}
}
