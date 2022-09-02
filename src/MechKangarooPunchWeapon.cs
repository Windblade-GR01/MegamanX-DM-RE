namespace MMXOnline;

public class MechKangarooPunchWeapon : Weapon
{
	public MechKangarooPunchWeapon(Player player)
	{
		damager = new Damager(player, 6f, 26, 0.5f);
		ammo = 0f;
		index = 84;
		killFeedIndex = 49;
	}
}
