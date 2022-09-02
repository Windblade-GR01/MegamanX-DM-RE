namespace MMXOnline;

public class RakukojinWeapon : Weapon
{
	public RakukojinWeapon(Player player)
	{
		damager = new Damager(player, 4f, 12, 0.5f);
		index = 69;
		rateOfFire = 0f;
		weaponBarBaseIndex = 38;
		killFeedIndex = 37;
		type = 1;
		displayName = "Rakukojin";
		description = new string[2] { "Drop with a metal blade that deals more damage", "the faster Zero is falling." };
	}
}
