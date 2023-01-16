namespace MMXOnline;

public class ZSaberProjSwing : Weapon
{
	public ZSaberProjSwing(Player player)
	{
		index = 66;
		killFeedIndex = 9;
		damager = new Damager(player, 3f, 26, 0.5f);
	}
}
