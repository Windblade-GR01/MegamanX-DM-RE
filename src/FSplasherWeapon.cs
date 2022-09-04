namespace MMXOnline;

public class FSplasherWeapon : Weapon
{
	public FSplasherWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 65;
		killFeedIndex = 109;
		type = 1;
		displayName = "F-Splasher";
		description = new string[2] { "An aerial dash attack forward.", "Also provides a good speed boost." };
	}

	public override void attack(Character character)
	{
		if (character.dashedInAir <= 0 && !(shootTime > 0f))
		{
			shootTime = 1f;
			character.changeState(new FSplasherState(), forceChange: true);
		}
	}
}
