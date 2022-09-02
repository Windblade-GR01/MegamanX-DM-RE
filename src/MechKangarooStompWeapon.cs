namespace MMXOnline;

public class MechKangarooStompWeapon : Weapon
{
	public MechKangarooStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 87;
		killFeedIndex = 58;
	}
}
