namespace MMXOnline;

public class DrDopplerWeapon : MaverickWeapon
{
	public int ballType;

	public DrDopplerWeapon(Player player)
		: base(player)
	{
		index = 64;
		weaponSlotIndex = 92;
		displayName = "Dr. Doppler";
	}
}
