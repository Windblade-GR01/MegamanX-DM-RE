namespace MMXOnline;

public class WheelGBiteState : MaverickState
{
	private int state;

	private bool once;

	public WheelGBiteState()
		: base("eat_start", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();

		if (maverick.frameIndex == 6 && !once)
		{
			maverick.playSound("wheelgBite", forcePlay: false, sendRpc: true);
			once = true;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.frameSpeed = 1f;
	}
}
