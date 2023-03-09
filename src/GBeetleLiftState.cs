namespace MMXOnline;

public class GBeetleLiftState : MaverickState
{
	public Actor grabbedChar;

	private float timeWaiting;

	private bool grabbedOnce;

	public GBeetleLiftState(Actor grabbedChar)
		: base("dash_lift")
	{
		this.grabbedChar = grabbedChar;
	}

	public override void update()
	{
		base.update();
		if (!grabbedOnce && grabbedChar != null &&
			getGrabVictim(grabbedChar) == null &&
			maverick.frameIndex > 1 && timeWaiting < 0.5f
		) {
			maverick.frameSpeed = 0f;
			timeWaiting += Global.spf;
		}
		else
		{
			maverick.frameSpeed = 1f;
		}
		if (getGrabVictim(grabbedChar) != null || grabbedChar != null) {
			grabbedOnce = true;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
