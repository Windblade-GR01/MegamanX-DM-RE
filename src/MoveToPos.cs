namespace MMXOnline;

public class MoveToPos : AIState
{
	public Point dest;

	public MoveToPos(Character character, Point dest)
		: base(character)
	{
		this.dest = dest;
		facePlayer = false;
		randomlyChangeState = false;
		randomlyChargeWeapon = true;
	}

	public override void update()
	{
		base.update();
		int dir = 0;
		if (character.pos.x - dest.x > 5f)
		{
			dir = -1;
			base.player.press("left");
		}
		else if (character.pos.x - dest.x < -5f)
		{
			dir = 1;
			base.player.press("right");
		}
		else
		{
			base.ai.changeState(new AimAtPlayer(character));
		}
		if (character.sweepTest(new Point(dir * 5, 0f)) != null)
		{
			base.ai.changeState(new AimAtPlayer(character));
		}
	}
}
