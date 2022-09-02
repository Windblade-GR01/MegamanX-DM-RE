namespace MMXOnline;

public class QuakeBlazerWeapon : Weapon
{
	public QuakeBlazerWeapon(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.5f);
		index = 70;
		rateOfFire = 0.3f;
		weaponBarBaseIndex = 38;
		killFeedIndex = 82;
		type = 2;
		displayName = "Quake Blazer";
		description = new string[2] { "A dive attack that can burn enemies", "and knock them downwards." };
	}
}
