using System;

namespace MMXOnline;

public class KuuenbuWeapon : Weapon
{
	public KuuenbuWeapon(Player player)
	{
		damager = new Damager(player, 3f, 0, 0.5f);
		index = 87;
		weaponBarBaseIndex = 21;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 48;
		killFeedIndex = 121;
		type = 0;
		displayName = "Kuuenzan";
		description = new string[1] { "Standard spin attack in the air." };
	}

	public static Weapon getWeaponFromIndex(Player player, int index)
	{
		return index switch
		{
			0 => new KuuenbuWeapon(player), 
			1 => new FSplasherWeapon(player), 
			2 => new HyorogaWeapon(player), 
			_ => throw new Exception("Invalid Zero air special weapon index!"), 
		};
	}
}
