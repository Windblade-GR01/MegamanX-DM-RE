namespace MMXOnline;

public class WheelGBiteState : MaverickState
{
	private int state;

	public WheelGBiteState()
		: base("eat_start", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();
	
		if (state == 0)
		{
			if (base.input.isHeld("shoot", base.player) && maverick.frameIndex == 4)
			{
				state = 1;
			}
		}
		else if (state == 1)
		{
			if (base.input.isHeld("shoot", base.player))
			{
				maverick.frameIndex = 4;
				maverick.frameSpeed = 0f;
				maverick.turnToInput(base.input, base.player);
			}
			else
			{
				state = 2;
				maverick.frameSpeed = 1f;
			}
		}
		if (maverick.frameIndex == 6 && !once)
		{
			maverick.playSound("wheelgBite", forcePlay: false, sendRpc: true);
			once = true;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.frameSpeed = 1f;
	}
}
