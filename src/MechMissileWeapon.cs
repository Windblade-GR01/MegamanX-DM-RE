namespace MMXOnline;

public class MechMissileWeapon : Weapon
{
	public MechMissileWeapon(Player player)
	{
		damager = new Damager(player, 1f, 26, 0.1f);
		ammo = 0f;
		index = 108;
		killFeedIndex = 50;
	}
}
