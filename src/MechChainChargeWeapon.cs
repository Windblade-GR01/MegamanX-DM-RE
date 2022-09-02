namespace MMXOnline;

public class MechChainChargeWeapon : Weapon
{
	public MechChainChargeWeapon(Player player)
	{
		damager = new Damager(player, 1f, 26, 0.1f);
		ammo = 0f;
		index = 90;
		killFeedIndex = 49;
	}
}
