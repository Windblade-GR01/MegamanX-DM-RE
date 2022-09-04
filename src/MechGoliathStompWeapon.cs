namespace MMXOnline;

public class MechGoliathStompWeapon : Weapon
{
	public MechGoliathStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 98;
		killFeedIndex = 60;
	}
}
