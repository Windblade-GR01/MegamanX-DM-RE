namespace MMXOnline;

public class XUPPunch : Weapon
{
	public XUPPunch(Player player)
	{
		rateOfFire = 0.75f;
		index = 33;
		killFeedIndex = 167;
		damager = new Damager(player, 4f, 26, 0.5f);
	}
}
