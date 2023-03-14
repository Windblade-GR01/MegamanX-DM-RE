namespace MMXOnline;

public class ArmoredARollEnterState : MaverickState
{
	public ArmoredARollEnterState()
		: base("roll_enter", "")
	{
		superArmor = true;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.vel.y = -250f;
		maverick.frameSpeed = 0f;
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
			if (maverick.grounded || stateTime >= 0.65)
			{
				maverick.changeState(new ArmoredARollState());
			}
		}
	}
}
