namespace MMXOnline;

public class ShoryukenWeapon : Weapon
{
	public ShoryukenWeapon(Player player)
	{
		damager = new Damager(player, 12f, 26, 1f);
		ammo = 0f;
		index = 30;
		weaponBarBaseIndex = 32;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 32;
	}
}
