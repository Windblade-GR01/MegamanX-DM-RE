namespace MMXOnline;

public class VelGPounceState : MaverickState
{
	public VelGPounceState()
		: base("pounce")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.grounded && stateTime > 0.05f)
		{
			landingCode();
			return;
		}
		wallClimbCode();
		if (Global.level.checkCollisionActor(maverick, 0f, -1f) != null && maverick.vel.y < 0f)
		{
			maverick.vel.y = 0f;
		}
		maverick.move(new Point(maverick.xDir * 300, 0f));
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
