namespace MMXOnline;

public class FStagWallDashState : MaverickState
{
	public FStagWallDashState()
		: base("wall_dash")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.grounded)
		{
			landingCode();
			return;
		}
		wallClimbCode();
		if (Global.level.checkCollisionActor(maverick, 0f, -1f) != null && maverick.vel.y < 0f)
		{
			maverick.vel.y = 0f;
		}
		maverick.move(new Point(maverick.xDir * 350, 0f));
	}
}
