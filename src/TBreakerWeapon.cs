namespace MMXOnline;

public class TBreakerWeapon : Weapon
{
	public TBreakerWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 84;
		killFeedIndex = 107;
		type = 2;
		displayName = "Dairettsui";
		description = new string[1] { "A mighty hammer technique that can shatter barriers." };
	}

	public override void attack(Character character)
	{
		if (shootTime == 0f)
		{
			shootTime = 0f;
			character.changeState(new TBreakerState(isAlt: false), forceChange: true);
		}
	}

	public override void attack2(Character character)
	{
		if (shootTime == 0f)
		{
			shootTime = 0f;
			character.changeState(new TBreakerState(isAlt: true), forceChange: true);
		}
	}
}
