namespace MMXOnline;

public class MorphMSweepState : MaverickState
{
	private float shootTime;

	private float xVel;

	private float yVel;

	private const float maxSpeed = 250f;

	private const float startSpeed = 50f;

	public MorphMSweepState()
		: base("sweep", "sweep_start")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		Helpers.decrementTime(ref shootTime);
		if (base.isAI || base.input.isHeld("shoot", base.player))
		{
			Helpers.decrementTime(ref maverick.ammo);
			if (shootTime == 0f)
			{
				shootTime = 0.15f;
				Point shootPos = maverick.getFirstPOIOrDefault().addRand(10, 5);
				new MorphMPowderProj(maverick.weapon, shootPos, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		Point inputDir = base.input.getInputDir(base.player);
		if (inputDir.x != 0f && MathF.Sign(inputDir.x) != maverick.xDir)
		{
			xVel = MathF.Clamp(xVel + inputDir.x * 1000f * Global.spf, -250f, 250f);
			if (xVel < 0f)
			{
				maverick.xDir = -1;
			}
			else if (xVel > 0f)
			{
				maverick.xDir = 1;
			}
		}
		else
		{
			xVel = MathF.Clamp(xVel + (float)(maverick.xDir * 400) * Global.spf, -250f, 250f);
		}
		if (inputDir.y == 0f)
		{
			float yVelSign = MathF.Sign(yVel);
			if (yVelSign == 0f)
			{
				yVelSign = 1f;
			}
			yVel = MathF.Clamp(yVel + yVelSign * 1000f * Global.spf, -100f, 100f);
		}
		else
		{
			yVel = MathF.Clamp(yVel + inputDir.y * 1000f * Global.spf, -100f, 100f);
		}
		Point moveAmount = new Point(xVel, yVel);
		CollideData hit = checkCollisionNormal(moveAmount.x * Global.spf, moveAmount.y * Global.spf);
		if (hit != null)
		{
			if (hit.getNormalSafe().isCeilingNormal())
			{
				yVel *= -1f;
			}
			else
			{
				if (!hit.getNormalSafe().isSideways())
				{
					changeBack();
					return;
				}
				maverick.xDir *= -1;
				xVel *= -0.5f;
			}
		}
		moveAmount = new Point(xVel, yVel);
		maverick.move(moveAmount);
		if (maverick.ammo <= 0f)
		{
			changeBack();
		}
		else if (!base.isAI && !base.input.isHeld("dash", base.player))
		{
			changeBack();
		}
		else if (base.isAI && stateTime > 1f)
		{
			changeBack();
		}
		else if (stateTime > 2.5f)
		{
			changeBack();
		}
	}

	public void changeBack()
	{
		if (maverick.ctfFlag == null) {
			maverick.changeState(new MFly(), ignoreCooldown: true);
		} else {
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
		maverick.isFlying = true;
		xVel = (float)maverick.xDir * 50f;
	}
}
