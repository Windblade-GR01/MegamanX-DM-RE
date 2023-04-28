namespace MMXOnline;

public class MechKangarooPunchWeapon : Weapon
{
	public MechKangarooPunchWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.4f);
		ammo = 0f;
		index = 97;
		killFeedIndex = 49;
	}
}
