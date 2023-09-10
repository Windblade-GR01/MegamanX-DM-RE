namespace MMXOnline;

public class VoltCBounce : MaverickState
{
	public VoltCBounce() : base("jump", "") {
		canActAir = true;
	}

	public override void update()
	{
		base.update();
		if (maverick.vel.y * maverick.getYMod() > 0f)
		{
			maverick.changeState(new MFall());
		}
		else
		{
			airCode();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.vel.y = (0f - maverick.getJumpPower()) * 0.6f;
	}
}
