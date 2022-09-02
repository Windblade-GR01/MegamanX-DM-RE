namespace MMXOnline;

public class MechHawkStompWeapon : Weapon
{
	public MechHawkStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 88;
		killFeedIndex = 59;
	}
}
