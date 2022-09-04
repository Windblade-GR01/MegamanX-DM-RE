namespace MMXOnline;

public class MegaPunchWeapon : Weapon
{
	public MegaPunchWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 88;
		killFeedIndex = 106;
		type = 3;
	}

	public override void attack(Character character)
	{
		character.changeState(new MegaPunchState(isAlt: false), forceChange: true);
	}

	public override void attack2(Character character)
	{
		character.changeState(new MegaPunchState(isAlt: true), forceChange: true);
	}
}
