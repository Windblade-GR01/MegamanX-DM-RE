namespace MMXOnline;

public class MorphMHatchState : MaverickState
{
	private float riseDist;

	public MorphMHatchState()
		: base("fall", "")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.grounded)
		{
			maverick.grounded = false;
			maverick.incPos(new Point(0f, -5f));
		}
		maverick.move(new Point(0f, -75f));
		riseDist += Global.spf * 75f;
		if (riseDist > 37.5f)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
	}
}
