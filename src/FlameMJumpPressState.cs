namespace MMXOnline;

public class FlameMJumpPressState : MaverickState
{
	public FlameMJumpPressState()
		: base("fall")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null && maverick.grounded)
		{
			landingCode();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.vel = new Point(0f, 300f);
		canLandCustom = false;
	}
}
