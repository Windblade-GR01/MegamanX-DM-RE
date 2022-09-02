namespace MMXOnline;

public class VelGPounceStartState : MaverickState
{
	public VelGPounceStartState()
		: base("jump_start")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.isAnimOver())
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * 0.75f;
			maverick.changeState(new VelGPounceState());
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
