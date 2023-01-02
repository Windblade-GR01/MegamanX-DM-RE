namespace MMXOnline;

public class MechChainWeapon : Weapon
{
	public MechChainWeapon(Player player)
	{
		damager = new Damager(player, 1f, 26, 0.1f);
		ammo = 0f;
		index = 107;
		killFeedIndex = 49;
	}
}
