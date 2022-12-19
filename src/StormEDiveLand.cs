namespace MMXOnline;

public class StormEDiveLand : MaverickState
{
	private Point slideVel;

	public StormEDiveLand()
		: base("dive", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (!maverick.grounded)
		{
			maverick.changeState(new MFall());
			return;
		}
		maverick.move(new Point(slideVel.x * (float)maverick.xDir, 0f));
		slideVel.x -= Global.spf * 750f;
		if (slideVel.x <= 0f)
		{
			slideVel.x = 0f;
			maverick.changeState(new MIdle());
		}
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
		slideVel = new Point(250f, 0f);
	}
}
