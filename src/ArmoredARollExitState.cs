namespace MMXOnline;

public class ArmoredARollExitState : MaverickState
{
	public ArmoredARollExitState()
		: base("roll_exit", "")
	{
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.vel.y = -250f;
		maverick.frameSpeed = 0f;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		(maverick as ArmoredArmadillo).rollCooldown = 4f;
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			maverick.stopCeiling();
			if (maverick.vel.y > 0f)
			{
				maverick.frameSpeed = 1f;
			}
			if (maverick.grounded)
			{
				maverick.changeState(new MIdle());
			}
		}
	}
}
