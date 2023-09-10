namespace MMXOnline;

public class MLand : MaverickState
{
	private float landingVelY;

	private bool jumpHeldOnce;

	public MLand(float landingVelY) : base("land", "") {
		this.landingVelY = landingVelY;
		canActGround = true;
		usesDefaultLand = true;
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
		if (!maverick.isHeavy) {
			maverick.playSound("land", sendRpc: true);
		}
	}

	public override void update()
	{
		base.update();
		if (base.player == null) {
			return;
		}
		if (maverick.grounded) {
			groundCode();
		}
		float landTime = 6;

		float xDir = maverick.checkXDir();
		if (xDir != 0) {
			maverick.xDir = (int)xDir;
			maverick.move(new Point(xDir * maverick.getRunSpeed(), 0));
		}
		if (!maverick.isHeavy) {
			landTime = 16;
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
					return;
				}
				else
				{
					maverick.changeState(new MIdle());
					return;
				}
			}
		} else if (maverick is BubbleCrab bc && bc.shield != null) {
			jumpHeldOnce = jumpHeldOnce || base.input.isHeld("jump", base.player);
			if (!once) {
				once = true;
				bc.shield.startShieldBounceY();
				bc.playSound("bcrabBounce", forcePlay: false, sendRpc: true);
			}
			if (bc.isAnimOver() || bc.shield.shieldBounceTimeY > bc.shield.halfShieldBounceMaxTime) {
				if (jumpHeldOnce) {
					float additionalJumpPower = 1f + (landingVelY / 400) * 0.25f;
					bc.changeState(new MJumpStart(additionalJumpPower));
					return;
				} else {
					maverick.changeState(new MIdle());
					return;
				}
			}
		}
		else if (maverick.isAnimOver() || stateTime > Global.spf * landTime)
		{
			maverick.changeState(new MIdle());
			return;
		}
	}
}
