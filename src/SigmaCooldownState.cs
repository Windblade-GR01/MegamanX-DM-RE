namespace MMXOnline;

public class SigmaCooldownState : CharState
{
	public SigmaCooldownState(string sprite)
		: base(sprite)
	{
	}

	public override void update()
	{
		base.update();
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}
}
