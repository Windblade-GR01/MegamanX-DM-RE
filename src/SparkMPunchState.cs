namespace MMXOnline;

public class SparkMPunchState : MaverickState
{
	public float dustTime;

	public SparkMPunchState()
		: base("punch", "")
	{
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
