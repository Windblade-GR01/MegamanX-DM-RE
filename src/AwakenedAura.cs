namespace MMXOnline;

public class AwakenedAura : Weapon
{
	public AwakenedAura(Player player)
	{
		index = 82;
		killFeedIndex = 87;
		damager = new Damager(player, 2f, 0, 0.5f);
	}
}
