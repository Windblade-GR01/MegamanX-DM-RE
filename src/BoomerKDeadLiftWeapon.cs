namespace MMXOnline;

public class BoomerKDeadLiftWeapon : Weapon
{
	public BoomerKDeadLiftWeapon(Player player)
	{
		damager = new Damager(player, 6f, 26, 0.5f);
		index = 154;
		killFeedIndex = 97;
	}
}
