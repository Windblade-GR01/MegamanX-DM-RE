namespace MMXOnline;

public class NeonTPounceState : MaverickState
{
	public bool isWallPounce;

	public NeonTPounceState() : base("fall") {
		canActAir = true;
	}

	public override void update()
	{
		base.update();
		if (maverick.grounded)
		{
			landingCode();
			return;
		}
		if (stateTime > 0.25f)
		{
			wallClimbCode();
		}
		if (Global.level.checkCollisionActor(maverick, 0f, -1f) != null && maverick.vel.y < 0f)
		{
			maverick.vel.y = 0f;
		}
		maverick.move(new Point((float)maverick.xDir * (isWallPounce ? 325f : 275f), 0f));
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (oldState is MWallSlide)
		{
			isWallPounce = true;
		}
	}
}
