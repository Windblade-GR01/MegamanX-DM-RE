namespace MMXOnline;

public class ShippuugaWeapon : Weapon
{
	public ShippuugaWeapon(Player player)
	{
		damager = new Damager(player, 2f, 26, 0.5f);
		index = 74;
		weaponBarBaseIndex = 21;
		killFeedIndex = 39;
	}
}
