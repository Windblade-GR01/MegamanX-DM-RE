namespace MMXOnline;

public class AwakenedAura : Weapon
{
	public AwakenedAura(Player player)
	{
		index = 80;
		killFeedIndex = 87;
		damager = new Damager(player, 2f, 0, 0.75f);
	}
}
