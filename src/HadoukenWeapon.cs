namespace MMXOnline;

public class HadoukenWeapon : Weapon
{
	public HadoukenWeapon(Player player)
	{
		damager = new Damager(player, 12f, 26, 0.5f);
		ammo = 0f;
		index = 29;
		weaponBarBaseIndex = 19;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 14;
	}
}
