namespace MMXOnline;

public class OverdriveOJumpKickState : MaverickState
{
	public OverdriveOJumpKickState()
		: base("skip")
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
		if (Global.level.checkCollisionActor(maverick, 0f, -1f) != null && maverick.vel.y < 0f)
		{
			maverick.vel.y = 0f;
		}
		maverick.move(new Point(maverick.xDir * 300, 0f));
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.vel.y = (0f - maverick.getJumpPower()) * 0.75f;
	}
}
