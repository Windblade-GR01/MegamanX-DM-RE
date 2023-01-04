namespace MMXOnline;

public class MechKangarooStompWeapon : Weapon
{
	public MechKangarooStompWeapon(Player player)
	{
		damager = new Damager(player, 2f, 12, 0.75f);
		ammo = 0f;
		index = 102;
		killFeedIndex = 58;
	}
}
