namespace MMXOnline;

public class MLand : MaverickState
{
	private float landingVelY;

	private bool once;

	private bool jumpHeldOnce;

	public MLand(float landingVelY)
		: base("land", "")
	{
		this.landingVelY = landingVelY;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (landingVelY < 360f)
		{
			maverick.frameSpeed = 1.5f;
		}
		if (landingVelY < 315f)
		{
			maverick.frameSpeed = 2f;
		}
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (maverick is OverdriveOstrich oo)
		{
			if (oo.getRunSpeed() > 100f)
			{
				maverick.frameSpeed = 2f;
			}
			if (oo.getRunSpeed() > 200f)
			{
				maverick.frameSpeed = 3f;
			}
			if (maverick.isAnimOver() || oo.getRunSpeed() > 300f)
			{
				if (base.input.isHeld("left", base.player) || base.input.isHeld("right", base.player))
				{
					maverick.changeState(new MRun());
				}
				else
				{
					maverick.changeState(new MIdle());
				}
			}
		}
		else if (maverick is BubbleCrab bc && bc.shield != null)
		{
			jumpHeldOnce = jumpHeldOnce || base.input.isHeld("jump", base.player);
			if (!once)
			{
				once = true;
				bc.shield.startShieldBounceY();
				bc.playSound("bcrabBounce", forcePlay: false, sendRpc: true);
			}
			if (bc.isAnimOver() || bc.shield.shieldBounceTimeY > bc.shield.halfShieldBounceMaxTime)
			{
				if (jumpHeldOnce)
				{
					float additionalJumpPower = 1f + landingVelY / 400f * 0.25f;
					bc.changeState(new MJumpStart(additionalJumpPower));
				}
				else
				{
					maverick.changeState(new MIdle());
				}
			}
		}
		else if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
