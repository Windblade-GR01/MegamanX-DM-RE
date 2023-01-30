namespace MMXOnline;

public class MechKangarooStompWeapon : Weapon
{
	public MechKangarooStompWeapon(Player player)
	{
		damager = new Damager(player, 2, 26, 0.5f);
		ammo = 0f;
		index = 102;
		killFeedIndex = 58;
	}
}
