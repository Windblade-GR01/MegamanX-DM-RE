namespace MMXOnline;

public class DropKickWeapon : Weapon
{
	public DropKickWeapon(Player player)
	{
		damager = new Damager(player, 4f, 12, 0.5f);
		index = 89;
		rateOfFire = 0f;
		killFeedIndex = 112;
		type = 3;
	}
}
