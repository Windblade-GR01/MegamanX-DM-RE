namespace MMXOnline;

public class ArmoredARollState : MaverickState
{
	public Point rollDir;

	private const float rollSpeed = 300f;

	public int bounceCount;

	private float rollDirTime;

	private const float jumpPower = 350f;

	private float jumpHeldTime;

	public ArmoredARollState() : base("roll", "") {
		usesDefaultLand = true;
	}

	public override void update()
	{
		base.update();
		if (player == null) {
			return;
		}
		if (input.isPressed("dash", base.player) || maverick.ctfFlag != null) {
			maverick.changeState(new ArmoredARollExitState());
			return;
		}
		if (maverick.commandMode != (int)MaverickModeId.Summoner &&
			input.isPressed("jump", base.player) && maverick.grounded
		) {
			jumpHeldTime = Global.spf;
			maverick.vel.y = -250f;
		}
		if (jumpHeldTime > 0f)
		{
			if (!input.isHeld("jump", base.player))
			{
				jumpHeldTime = 0f;
			}
			else
			{
				jumpHeldTime += Global.spf;
				maverick.vel.y = -250f;
				if (jumpHeldTime > 0.25f)
				{
					jumpHeldTime = 0f;
				}
			}
		}
		Point moveAmount = rollDir.times(300f * Global.spf);
		float moveY = moveAmount.y + maverick.vel.y * Global.spf;
		CollideData hit = Global.level.checkCollisionActor(maverick, moveAmount.x, moveY - 2f, null, autoVel: true);
		Point? newRollDir = null;
		bool stopBouncing = false;
		if (hit != null)
		{
			Point normal = hit.getNormalSafe();
			if (Global.level.checkCollisionActor(maverick, 0f, moveY, null, autoVel: true) != null)
			{
				normal = new Point(0f, 1f);
			}
			if (!normal.isAngled())
			{
				if (normal.x != 0f)
				{
					maverick.xDir *= -1;
					newRollDir = new Point(maverick.xDir, 0f).normalize();
					if (input.isHeld("jump", base.player) && maverick.vel.y <= 0f)
					{
						jumpHeldTime = Global.spf;
						maverick.vel.y = -250f;
					}
				}
				else
				{
					newRollDir = new Point(maverick.xDir, 0f).normalize();
					if (normal.y < 0f && bounceCount > 8)
					{
						stopBouncing = true;
					}
					if (normal.y > 0f)
					{
						jumpHeldTime = 0f;
						maverick.vel.y = 0f;
					}
				}
			}
		}
		if (newRollDir.HasValue)
		{
			bounceCount++;
			rollDirTime = 0f;
			rollDir = newRollDir.Value;
			maverick.playSound("armoredaCrash", forcePlay: false, sendRpc: true);
			maverick.shakeCamera(sendRpc: true);
		}
		else
		{
			maverick.move(moveAmount, useDeltaTime: false);
			rollDirTime += Global.spf;
		}
		if (stopBouncing || maverick.ammo <= 0f)
		{
			maverick.changeState(new ArmoredARollExitState());
			return;
		}
		if ((maverick.commandMode == (int)MaverickModeId.Summoner ||
			maverick.commandMode == (int)MaverickModeId.Striker
			) && stateTime > 0.8f
		) {
			maverick.changeState(new ArmoredARollExitState());
			return;
		}
		if (maverick.commandMode == (int)MaverickModeId.Summoner &&
			maverick.grounded &&
			Global.level.checkCollisionActor(maverick, moveAmount.x * Global.spf * 5f, 20f) == null
		) {
			maverick.changeState(new ArmoredARollExitState());
			return;
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		rollDir = new Point(maverick.xDir, 0f);
		maverick.ignoreIce = true;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.ignoreIce = false;
		(maverick as ArmoredArmadillo).aiRollCooldown = ArmoredArmadillo.maxAiRollCooldown;
	}
}
