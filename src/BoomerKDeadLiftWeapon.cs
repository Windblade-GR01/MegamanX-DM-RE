namespace MMXOnline;

public class BoomerKDeadLiftWeapon : Weapon
{
	public BoomerKDeadLiftWeapon(Player player)
	{
		damager = new Damager(player, 5f, 26, 0.5f);
		index = 165;
		killFeedIndex = 97;
	}
}

public class BoomerKDeadLiftWeapon2 : Weapon
{
	public BoomerKDeadLiftWeapon2(Player player)
	{
		damager = new Damager(player, 0f, 0, 0.5f);
		index = (int)WeaponIds.BoomerKDeadLift;
		killFeedIndex = 97;
	}
}