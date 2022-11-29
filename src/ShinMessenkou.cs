namespace MMXOnline;

public class ShinMessenkou : Weapon
{
	public ShinMessenkou(Player player)
	{
		damager = new Damager(player, 4f, 26, 0.5f);
		ammo = 8f;
		rateOfFire = 0.60f;
		index = 78;
		killFeedIndex = 86;
		type = 3;
		weaponBarBaseIndex = 43;
		weaponBarIndex = 37;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return 16f;
	}
}
