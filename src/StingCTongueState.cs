namespace MMXOnline;

public class StingCTongueState : MaverickState
{
	public StingCTongueState(int type)
		: base(type switch
		{
			1 => "tongue2", 
			0 => "tongue", 
			_ => "tongue3", 
		}, "")
	{
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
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
