namespace MMXOnline;

public class ChillPSlideState : MaverickState
{
	public float slideTime;

	private float slideSpeed = 350f;

	private const float timeBeforeSlow = 0.75f;

	private const float slowTime = 0.5f;

	private bool soundOnce;

	public ChillPSlideState(bool isAI)
		: base("slide", "")
	{
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
	}

	public override void update()
	{
		base.update();
		if (base.player == null || !maverick.isAnimOver())
		{
			return;
		}
		if (!soundOnce)
		{
			soundOnce = true;
			maverick.playSound("chillpSlide", forcePlay: false, sendRpc: true);
		}
		slideTime += Global.spf;
		Point moveAmount = new Point((float)maverick.xDir * slideSpeed, 0f);
		CollideData collideData = Global.level.checkCollisionActor(maverick, moveAmount.x * Global.spf * 2f, -2f);
		if (collideData != null && collideData.isSideWallHit())
		{
			maverick.xDir *= -1;
			moveAmount.x *= -1f;
		}
		Point inputDir = base.input.getInputDir(base.player);
		if (inputDir.x != 0f && MathF.Sign(inputDir.x) != MathF.Sign(maverick.xDir))
		{
			slideTime += Global.spf;
		}
		if (base.input.isPressed("jump", base.player) && maverick.grounded && canDamageOrJump())
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * 0.75f;
		}
		if (!maverick.grounded && maverick.vel.y < 0f && Global.level.checkCollisionActor(maverick, 0f, maverick.vel.y * Global.spf * 2f) != null)
		{
			maverick.vel.y = 0f;
		}
		if (slideTime >= 0.75f)
		{
			float perc = 1f - (slideTime - 0.75f) / 0.5f;
			slideSpeed = 300f * perc;
			if (slideSpeed <= 1f)
			{
				maverick.changeState(new MIdle());
			}
		}
		maverick.move(moveAmount);
	}

	public bool canDamageOrJump()
	{
		if (slideTime > 0f)
		{
			return slideTime < 0.9375f;
		}
		return false;
	}
}
