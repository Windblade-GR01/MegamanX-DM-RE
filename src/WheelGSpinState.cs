namespace MMXOnline;

public class WheelGSpinState : MaverickState
{
	private int state;

	private float soundTime;

	public WheelGSpinState()
		: base("drill_start", "jump_start")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref soundTime);
		if (state == 0)
		{
			if (!inTransition())
			{
				state = 1;
				maverick.vel.y = 0f - maverick.getJumpPower();
			}
		}
		else if (state == 1)
		{
			bool underwater = maverick.isUnderwater();

			maverick.stopOnCeilingHit();
			if (maverick.grounded
				|| (!underwater && stateTime >= 0.92)
				|| (underwater && stateTime >= 2)
				|| (input.isPressed("dash", player) && (maverick.vel.y > 0 || underwater)))
			{
				maverick.changeSpriteFromName("drill_loop", resetFrame: true);
				maverick.useGravity = false;
				maverick.stopMoving();
				state = 2;
				stateTime = 0f;
				if (maverick.grounded) {
					maverick.pos.y -= 1;
					maverick.grounded = false;
				}
			}
		}
		else if (state == 2)
		{
			maverick.move(new Point(maverick.xDir * 250, 0f));
			if (soundTime == 0f)
			{
				soundTime = 0.247f;
				maverick.playSound("wheelgSpin", forcePlay: false, sendRpc: true);
			}
			if (stateTime > 0.75f)
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
		canLandCustom = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
