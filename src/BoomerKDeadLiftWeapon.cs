namespace MMXOnline;

public class BoomerKDeadLiftWeapon : Weapon
{
	public BoomerKDeadLiftWeapon(Player player)
	{
		damager = new Damager(player, 6f, 26, 0.5f);
		index = 155;
		killFeedIndex = 97;
	}
}
