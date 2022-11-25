namespace MMXOnline;

public class StormEEggState : MaverickState
{
	private bool once;

	private bool isGrounded;

	public StormEEggState(bool isGrounded)
		: base(isGrounded ? "eggshoot" : "air_eggshoot", "")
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

	public override void update()
	{
		base.update();
		maverick.stopOnCeilingHit();

		if (base.player != null)
		{
			if (!isGrounded && !maverick.isFlying && !maverick.grounded) {
				base.airMove();
			}

			if (maverick.frameIndex == 3 && !once)
			{
				once = true;
				Point poi = maverick.getFirstPOI().Value;
				new StormEEggProj(new StormEEggWeapon(), poi, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(isGrounded ? ((MaverickState)new MIdle()) : ((MaverickState)new MFall()));
			}
		}
	}
}
