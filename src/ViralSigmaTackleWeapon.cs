namespace MMXOnline;

public class ViralSigmaTackleWeapon : Weapon
{
	public ViralSigmaTackleWeapon(Player player)
	{
		index = 184;
		damager = new Damager(player, 4f, 26, 1f);
		killFeedIndex = 136;
	}
}
