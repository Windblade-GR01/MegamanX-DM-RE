namespace MMXOnline;

public class BCrabClawState : MaverickState
{
	public BCrabClawState()
		: base("jump_attack_start", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		maverick.turnToInput(base.input, base.player);
		genericJumpCode();
		if (!maverick.grounded)
		{
			maverick.changeState(new BCrabClawJumpState());
		}
		else if (base.isAI)
		{
			if (stateTime > 2f)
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
