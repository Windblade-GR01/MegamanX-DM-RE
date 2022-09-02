namespace MMXOnline;

public class MechPunchWeapon : Weapon
{
	public MechPunchWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.5f);
		ammo = 0f;
		index = 83;
		killFeedIndex = 18;
	}
}
