namespace MMXOnline;

public class DrDopplerDashStartState : MaverickState
{
	public DrDopplerDashStartState()
		: base("dash_charge", "")
	{
		stopMovingOnEnter = true;
		useGravity = false;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (maverick.isAnimOver())
		{
			maverick.changeState(new DrDopplerDashState());
		}
	}
}
