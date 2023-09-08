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
		airMove();

		if (base.player != null && maverick.isAnimOver()) {
			maverick.changeToIdleOrFall();
		}
	}
}
