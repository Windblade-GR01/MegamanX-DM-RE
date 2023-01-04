namespace MMXOnline;

public class MechDevilBearStompWeapon : Weapon
{
	public MechDevilBearStompWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.75f);
		ammo = 0f;
		index = 105;
		killFeedIndex = 177;
	}
}
