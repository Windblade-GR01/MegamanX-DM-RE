namespace MMXOnline;

public class MorphMCBurnState : MaverickState
{
	public MorphMCBurnState()
		: base("burn", "")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
