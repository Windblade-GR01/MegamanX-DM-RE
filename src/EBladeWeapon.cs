namespace MMXOnline;

public class EBladeWeapon : Weapon
{
	public EBladeWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.1f);
		index = 77;
		rateOfFire = 0.25f;
		weaponBarBaseIndex = 41;
		killFeedIndex = 36;
		type = 1;
		displayName = "E-Blade";
		description = new string[2] { "An electrical uppercut that flinches enemies", "and can hit multiple times." };
	}
}
