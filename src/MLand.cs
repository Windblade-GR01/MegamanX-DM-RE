namespace MMXOnline;

public class MLand : MaverickState
{
	private float landingVelY;

	public MLand(float landingVelY)
		: base("land", "")
	{
		this.landingVelY = landingVelY;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (landingVelY < 360f)
		{
			maverick.frameSpeed = 1.5f;
		}
		if (landingVelY < 315f)
		{
			maverick.frameSpeed = 2f;
		}
	}

	public override void update()
	{
		base.update();
		if (base.player != null && maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
