namespace MMXOnline;

public class MechStompWeapon : Weapon
{
	public MechStompWeapon(Player player)
	{
		damager = new Damager(player, 2, 12, 0.5f);
		ammo = 0f;
		index = 101;
		killFeedIndex = 19;
	}
}
