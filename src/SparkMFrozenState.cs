namespace MMXOnline;

public class SparkMFrozenState : MaverickState
{
	private bool once;

	public SparkMFrozenState()
		: base("freeze")
	{
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (maverick.frameIndex >= 1 && !once)
			{
				once = true;
				maverick.breakFreeze(base.player, maverick.getCenterPos(), sendRpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new MIdle());
			}
		}
	}
}
