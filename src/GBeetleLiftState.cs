namespace MMXOnline;

public class GBeetleLiftState : MaverickState
{
	public Character grabbedChar;

	private float timeWaiting;

	private bool grabbedOnce;

	public GBeetleLiftState(Character grabbedChar)
		: base("dash_lift")
	{
		this.grabbedChar = grabbedChar;
	}

	public override void update()
	{
		base.update();
		if (!grabbedOnce && grabbedChar != null && !grabbedChar.sprite.name.EndsWith("_grabbed") && maverick.frameIndex > 1 && timeWaiting < 0.5f)
		{
			maverick.frameSpeed = 0f;
			timeWaiting += Global.spf;
		}
		else
		{
			maverick.frameSpeed = 1f;
		}
		if (grabbedChar != null && grabbedChar.sprite.name.EndsWith("_grabbed"))
		{
			grabbedOnce = true;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
