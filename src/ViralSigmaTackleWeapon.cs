namespace MMXOnline;

public class ViralSigmaTackleWeapon : Weapon
{
	public ViralSigmaTackleWeapon(Player player)
	{
		index = 174;
		damager = new Damager(player, 6f, 26, 1f);
		killFeedIndex = 136;
	}
}
