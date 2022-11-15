namespace MMXOnline;

public class MFall : MaverickState
{
	public MFall(string transitionSprite = "")
		: base("fall", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			airCode();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (maverick.canFly && maverick.isFlying)
		{
			maverick.useGravity = false;
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
