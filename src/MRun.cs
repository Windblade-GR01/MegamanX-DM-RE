namespace MMXOnline;

public class MRun : MaverickState
{
	public MRun()
		: base("run", "")
	{
	}

	public override void update()
	{
		base.update();
		Point move = new Point(0f, 0f);
		if (base.input.isHeld("left", base.player))
		{
			maverick.xDir = -1;
			move.x = 0f - maverick.getRunSpeed();
		}
		else if (base.input.isHeld("right", base.player))
		{
			maverick.xDir = 1;
			move.x = maverick.getRunSpeed();
		}
		if (move.magnitude > 0f)
		{
			maverick.move(move);
		}
		else
		{
			maverick.changeState(new MIdle());
		}
		groundCode();
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		flySoundTime = 0f;
	}
}
