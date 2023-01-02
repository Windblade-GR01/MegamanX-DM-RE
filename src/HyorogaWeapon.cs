namespace MMXOnline;

public class HyorogaWeapon : Weapon
{
	public HyorogaWeapon(Player player)
	{
		damager = new Damager(player, 3f, 26, 0.06f);
		index = 86;
		killFeedIndex = 108;
		type = 2;
		displayName = "Hyoroga";
		description = new string[1] { "Cling to ceilings and rain down icicles with ATTACK." };
	}

	public override void attack(Character character)
	{
		for (int i = 1; i <= 4; i++)
		{
			CollideData collideData = Global.level.checkCollisionActor(character, 0f, -10 * i, null, autoVel: true);
			if (collideData != null && collideData.gameObject is Wall wall && !wall.isMoving && !wall.topWall && collideData.isCeilingHit())
			{
				character.changeState(new HyorogaStartState(), forceChange: true);
				break;
			}
		}
	}
}
