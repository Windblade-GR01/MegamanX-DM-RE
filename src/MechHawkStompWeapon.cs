namespace MMXOnline;

public class MechHawkStompWeapon : Weapon
{
	public MechHawkStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.75f);
		ammo = 0f;
		index = 98;
		killFeedIndex = 59;
	}
}
