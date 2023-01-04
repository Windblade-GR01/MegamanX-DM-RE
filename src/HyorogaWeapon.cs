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
		if (character.reversedGravity) {
			HyorogaWeapon.enterReversal(character);
			return;
		}
		for (int i = 1; i <= 7; i++)
		{
			CollideData collideData = Global.level.checkCollisionActor(character, 0f, -15 * character.getYMod() * i, null, autoVel: true);
			if (collideData != null && collideData.gameObject is Wall wall && !wall.isMoving && !wall.topWall) {
				HyorogaWeapon.enterReversal(character);
				break;
			}
		}
	}

	public static void enterReversal(Character character) {
		if (character.charState is HyorogaStartState && character.charState.stateTime > Global.spf) {
			character.charState.stateTime = 0;
			character.charState.onEnter(null);
		} else {
			character.changeState(new HyorogaStartState(), true);
		}
	}
}
