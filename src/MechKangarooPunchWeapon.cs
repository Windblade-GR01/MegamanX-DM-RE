namespace MMXOnline;

public class MechKangarooPunchWeapon : Weapon
{
	public MechKangarooPunchWeapon(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		ammo = 0f;
		index = 97;
		killFeedIndex = 49;
	}
}
