namespace MMXOnline;

public class FlameMStompWeapon : Weapon
{
	public FlameMStompWeapon(Player player)
	{
		index = 164;
		killFeedIndex = 100;
		damager = new Damager(player, 6f, 26, 0.5f);
	}
}
