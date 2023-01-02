namespace MMXOnline;

public class FakeZeroGuardState : MaverickState
{
	public FakeZeroGuardState()
		: base("guard", "")
	{
	}

	public override void update()
	{
		base.update();
		if (!base.input.isHeld("down", base.player))
		{
			maverick.changeToIdleOrFall();
		}
	}
}
