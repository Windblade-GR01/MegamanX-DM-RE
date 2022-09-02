namespace MMXOnline;

public class ZSaberProjSwing : Weapon
{
	public ZSaberProjSwing(Player player)
	{
		index = 64;
		killFeedIndex = 9;
		damager = new Damager(player, 4f, 26, 0.5f);
	}
}
