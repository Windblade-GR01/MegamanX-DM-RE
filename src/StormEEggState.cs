namespace MMXOnline;

public class StormEEggState : MaverickState
{
	private bool isGrounded;

	public StormEEggState(bool isGrounded)
		: base(isGrounded ? "air_eggshoot" : "air_eggshoot", "")
	{
		this.isGrounded = isGrounded;
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (!isGrounded && maverick.isFlying)
		{
			maverick.stopMoving();
			maverick.useGravity = false;
		}
	}

	public override void onExit(MaverickState newState) {
		maverick.useGravity = true;
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (!wasFlying) {
			airControl();
		}
		maverick.stopOnCeilingHit();

		if (base.player != null)
		{
			if (!isGrounded && !maverick.isFlying && !maverick.grounded) {
				airMove();
				attackJump();
			}

			if (maverick.frameIndex == 3 && !once)
			{
				once = true;
				Point poi = maverick.getFirstPOI().Value;
				new StormEEggProj(new StormEEggWeapon(), poi, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				if (isGrounded) {
					maverick.changeState(new MIdle());
				} else if (maverick.isFlying && maverick.ctfFlag == null) {
					maverick.changeState(new MFly());
				} else {
					maverick.changeState(new MFall());
				}
			}
		}
	}
}
