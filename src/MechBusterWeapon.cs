namespace MMXOnline;

public class MechBusterWeapon : Weapon
{
	public MechBusterWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 82;
		weaponBarBaseIndex = 53;
		weaponBarIndex = 53;
		killFeedIndex = 53;
	}
}
