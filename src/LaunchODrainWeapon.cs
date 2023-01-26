namespace MMXOnline;

public class LaunchODrainWeapon : Weapon
{
	public LaunchODrainWeapon(Player player)
	{
		index = 158;
		killFeedIndex = 96;
		damager = new Damager(player, 3f, 26, 0.5f);
	}
}
