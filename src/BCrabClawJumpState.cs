namespace MMXOnline;

public class BCrabClawJumpState : MaverickState
{
	public BCrabClawJumpState()
		: base("jump_attack", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		airCode();
		if (maverick.grounded)
		{
			maverick.changeState(new BCrabClawState());
		}
		else if (base.isAI)
		{
			if (stateTime > 1f)
			{
				maverick.changeToIdleOrFall();
			}
		}
		else if (!base.input.isHeld("dash", base.player))
		{
			maverick.changeToIdleOrFall();
		}
	}
}
