using System;

namespace MMXOnline;

public class RaijingekiWeapon : Weapon
{
	public RaijingekiWeapon(Player player)
	{
		damager = new Damager(player, 2f, 26, 0.06f);
		index = 67;
		weaponBarBaseIndex = 22;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 10;
		type = 0;
		displayName = "Raijingeki";
		description = new string[1] { "Powerful lightning attack." };
	}

	public static Weapon getWeaponFromIndex(Player player, int index)
	{
		return index switch
		{
			0 => new RaijingekiWeapon(player), 
			1 => new SuiretsusenWeapon(player), 
			2 => new TBreakerWeapon(player), 
			3 => new MegaPunchWeapon(player), 
			_ => throw new Exception("Invalid Zero air special weapon index!"), 
		};
	}

	public override void attack(Character character)
	{
		character.changeState(new Raijingeki(isAlt: false), forceChange: true);
	}

	public override void attack2(Character character)
	{
		character.changeState(new Raijingeki(isAlt: true), forceChange: true);
	}
}
