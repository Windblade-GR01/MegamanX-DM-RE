namespace MMXOnline;

public class UndisguiseWeapon : AxlWeapon
{
	public UndisguiseWeapon()
		: base(0)
	{
		ammo = 0f;
		index = 128;
		weaponSlotIndex = 50;
		sprite = "axl_arm_pistol";
	}
}
