namespace MMXOnline;

public class UndisguiseWeapon : AxlWeapon
{
	public UndisguiseWeapon()
		: base(0)
	{
		ammo = 0f;
		index = 131;
		weaponSlotIndex = 50;
		sprite = "axl_arm_pistol";
		isRealWeapon = false;
	}
}
