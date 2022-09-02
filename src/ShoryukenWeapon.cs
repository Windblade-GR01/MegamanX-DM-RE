namespace MMXOnline;

public class ShoryukenWeapon : Weapon
{
	public ShoryukenWeapon(Player player)
	{
		damager = new Damager(player, 1000f, 26, 0.5f);
		ammo = 0f;
		index = 30;
		weaponBarBaseIndex = 32;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 32;
	}
}
