namespace MMXOnline;

public class VelGMeleeWeapon : Weapon
{
	public VelGMeleeWeapon(Player player)
	{
		index = 180;
		killFeedIndex = 101;
		damager = new Damager(player, 2f, 13, 1f);
	}
}
