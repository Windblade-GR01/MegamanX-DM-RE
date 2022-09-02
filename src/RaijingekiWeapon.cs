namespace MMXOnline;

public class RaijingekiWeapon : Weapon
{
	public RaijingekiWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 65;
		weaponBarBaseIndex = 22;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 10;
	}
}
