namespace MMXOnline;

public class SuiretsusenWeapon : Weapon
{
	public SuiretsusenWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 81;
		killFeedIndex = 110;
		type = 1;
		displayName = "Suiretsusen";
		description = new string[1] { "Water element spear with good reach." };
	}

	public override void attack(Character character)
	{
		if (shootTime == 0f)
		{
			shootTime = 0f;
			character.changeState(new SuiretsusanState(isAlt: false), forceChange: true);
		}
	}

	public override void attack2(Character character)
	{
		if (shootTime == 0f)
		{
			shootTime = 0f;
			character.changeState(new SuiretsusanState(isAlt: true), forceChange: true);
		}
	}
}
