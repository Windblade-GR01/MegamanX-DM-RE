namespace MMXOnline;

public class MagnaCCeilingStartState : MaverickState
{
	public MagnaCCeilingStartState()
		: base("gravity_shift", "")
	{
	}

	public override void update()
	{
		airMove();
		base.update();
		if (!maverick.reversedGravity && maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
		else if (maverick.deltaPos.isCloseToZero() && maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.reverseGravity();
	}

	public override void onExit(MaverickState newState)
	{
		maverick.useGravity = true;
		base.onExit(newState);
	}
}
