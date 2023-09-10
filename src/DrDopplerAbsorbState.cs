namespace MMXOnline;

public class DrDopplerAbsorbState : MaverickState
{
	public DrDopplerAbsorbState()
		: base("absorb", "")
	{
		exitOnAnimEnd = true;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		if (maverick.ammo <= 0f)
		{
			maverick.changeToIdleOrFall();
		}
		else if (base.input.isHeld("special1", base.player) && maverick.frameIndex == 13)
		{
			maverick.frameIndex = 9;
		}
	}
}
