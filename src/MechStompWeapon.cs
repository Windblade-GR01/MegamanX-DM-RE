namespace MMXOnline;

public class MechStompWeapon : Weapon
{
	public MechStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 86;
		killFeedIndex = 19;
	}
}
