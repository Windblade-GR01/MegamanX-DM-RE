namespace MMXOnline;

public class BoomerKDeadLiftWeapon : Weapon
{
	public BoomerKDeadLiftWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0);
		index = (int)WeaponIds.BoomerKDeadLift; // 163;
		killFeedIndex = 97;
	}
}

public class BoomerKDeadLiftWeapon2 : Weapon
{
	public BoomerKDeadLiftWeapon2(Player player)
	{
		damager = new Damager(player, 2f, 0, 0);
		index = (int)WeaponIds.BoomerKDeadLift;
		killFeedIndex = 97;
	}
}