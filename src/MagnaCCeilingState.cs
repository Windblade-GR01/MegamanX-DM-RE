namespace MMXOnline;

public class MagnaCCeilingState : MaverickState
{
	public MagnaCCeilingState()
		: base("drain", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.input.isPressed("jump", base.player))
		{
			maverick.changeToIdleOrFall();
		}
	}
}
