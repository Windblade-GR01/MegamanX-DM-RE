namespace MMXOnline;

public class MechTorpedoWeapon : Weapon
{
	public MechTorpedoWeapon(Player player)
	{
		damager = new Damager(player, 1f, 26, 0.1f);
		ammo = 0f;
		index = 102;
		weaponBarBaseIndex = 52;
		weaponBarIndex = 52;
		killFeedIndex = 52;
	}
}
