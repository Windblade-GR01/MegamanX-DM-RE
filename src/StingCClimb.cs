namespace MMXOnline;

public class StingCClimb : MaverickState
{
	public StingCClimb()
		: base("climb")
	{
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.frameSpeed = 1f;
		maverick.useGravity = true;
	}

	public override void update()
	{
		base.update();
		maverick.stopMoving();
		if (inTransition())
		{
			return;
		}
		maverick.frameSpeed = 0f;
		Point oldPos = maverick.pos;
		if (base.input.isHeld("up", base.player))
		{
			maverick.move(new Point(0f, -75f));
			maverick.frameSpeed = 1f;
		}
		else if (base.input.isHeld("down", base.player))
		{
			maverick.move(new Point(0f, 75f));
			maverick.frameSpeed = 1f;
		}
		if (base.input.isHeld("left", base.player))
		{
			maverick.move(new Point(-75f, 0f));
			maverick.frameSpeed = 1f;
		}
		else if (base.input.isHeld("right", base.player))
		{
			maverick.move(new Point(75f, 0f));
			maverick.frameSpeed = 1f;
		}
		maverick.turnToInput(base.input, base.player);
		if (!base.player.isAI && base.input.isPressed("jump", base.player))
		{
			maverick.changeState(new MFall());
		}
		bool lastFrameHitLadder = hitLadder;
		if (!checkClimb())
		{
			if (!lastFrameHitLadder)
			{
				maverick.changePos(oldPos);
			}
			else
			{
				maverick.changeState(new MFall());
			}
		}
		if (maverick.grounded)
		{
			maverick.changeState(new MIdle());
		}
	}
}
