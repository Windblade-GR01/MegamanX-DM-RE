namespace MMXOnline;

public class VelGMeleeWeapon : Weapon
{
	public VelGMeleeWeapon(Player player)
	{
		index = 177;
		killFeedIndex = 101;
		damager = new Damager(player, 3f, 26, 0.5f);
	}
}
