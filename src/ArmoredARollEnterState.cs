namespace MMXOnline;

public class ArmoredARollEnterState : MaverickState
{
	public ArmoredARollEnterState()
		: base("roll_enter", "")
	{
		//superArmor = true;
		usesDefaultLand = true;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (maverick.grounded || maverick.vel.y < 0) {
			maverick.vel.y = -200f;
		}
		maverick.frameSpeed = 0f;
	}

	public override void onExit(MaverickState newState) {
		base.onExit(newState);
		(maverick as ArmoredArmadillo).aiRollCooldown = ArmoredArmadillo.maxAiRollCooldown;
	}

	public override void update()
	{
		base.update();
		airMove();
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
