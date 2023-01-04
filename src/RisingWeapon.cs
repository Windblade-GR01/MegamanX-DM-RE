namespace MMXOnline;

public class RisingWeapon : Weapon
{
	public RisingWeapon(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.5f);
		index = 78;
		rateOfFire = 0.1f;
		weaponBarBaseIndex = 41;
		killFeedIndex = 83;
		type = 2;
		displayName = "Tenretsujin";
		description = new string[2] { "A fast, element-neutral uppercut.", "Can be used in the air to gain height." };
	}
}
