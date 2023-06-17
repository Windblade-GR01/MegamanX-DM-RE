namespace MMXOnline;

public class NeonTDashClawState : MaverickState
{
	private float velX;

	private bool isAir;

	public NeonTDashClawState(bool isAir = false)
		: base("dash_slash", "")
	{
		exitOnAnimEnd = true;
		enterSound = "neontSlash";
		this.isAir = isAir;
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
		if (isAir) {
			maverick.useGravity = false;
		}
	}

	public override void onExit(MaverickState newState) {
		maverick.useGravity = true;
		base.onExit(newState);
	}
}
