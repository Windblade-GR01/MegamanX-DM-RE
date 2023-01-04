namespace MMXOnline;

public class MechGoliathStompWeapon : Weapon
{
	public MechGoliathStompWeapon(Player player)
	{
		damager = new Damager(player, 2, 12, 0.5f);
		ammo = 0f;
		index = 100;
		killFeedIndex = 60;
	}
}
