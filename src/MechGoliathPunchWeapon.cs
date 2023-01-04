namespace MMXOnline;

public class MechGoliathPunchWeapon : Weapon
{
	public MechGoliathPunchWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		ammo = 0f;
		index = 98;
		killFeedIndex = 57;
	}
}
