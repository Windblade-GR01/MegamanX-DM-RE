namespace MMXOnline;

public class NeonTDashClawState : MaverickState
{
	private float velX;

	public NeonTDashClawState()
		: base("dash_slash", "")
	{
		exitOnAnimEnd = true;
		enterSound = "neontSlash";
	}

	public override void update()
	{
		base.update();
		maverick.move(new Point(velX, 0f));
		velX = Helpers.lerp(velX, 0f, Global.spf * 5f);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		velX = maverick.xDir * 250;
	}
}
