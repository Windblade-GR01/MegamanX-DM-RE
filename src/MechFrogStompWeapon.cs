namespace MMXOnline;

public class MechFrogStompWeapon : Weapon
{
	public MechFrogStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 104;
		killFeedIndex = 51;
	}
}
