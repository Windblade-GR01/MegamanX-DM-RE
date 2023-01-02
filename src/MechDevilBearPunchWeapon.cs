namespace MMXOnline;

public class MechDevilBearPunchWeapon : Weapon
{
	public MechDevilBearPunchWeapon(Player player)
	{
		damager = new Damager(player, 2f, 26, 0.25f);
		ammo = 0f;
		index = 99;
		killFeedIndex = 176;
	}
}
