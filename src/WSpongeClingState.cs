namespace MMXOnline;

public class WSpongeClingState : MaverickState
{
	private new int jumpFramesHeld;

	private new int maxJumpFrames = 1;

	private bool jumpedOnce;

	public WSpongeClingState()
		: base("cling", "")
	{
	}

	public override void update()
	{
		base.update();
		Point inputDir = base.input.getInputDir(base.player);
		if (MathF.Sign(inputDir.x) == maverick.xDir && maverick.getHitWall(maverick.xDir * 5, 0f) == null)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		if (maverick.isAnimOver())
		{
			bool jumpHeld = base.input.isHeld("jump", base.player);
			if (jumpHeld)
			{
				jumpFramesHeld++;
				if (jumpFramesHeld >= maxJumpFrames)
				{
					jumpFramesHeld = maxJumpFrames;
					jumpHeld = false;
				}
			}
			if (!jumpHeld && !jumpedOnce && jumpFramesHeld > 0)
			{
				jumpedOnce = true;
				maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier();
				jumpFramesHeld = 0;
				maverick.changeState(new MJump
				{
					fromCling = true
				});
				return;
			}
		}
		if (MathF.Sign(inputDir.x) != maverick.xDir)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
		maverick.stopMoving();
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}

	public new float getJumpModifier()
	{
		if (jumpFramesHeld == 1)
		{
			return 1f;
		}
		if (jumpFramesHeld == 2)
		{
			return 1f;
		}
		if (jumpFramesHeld == 3)
		{
			return 1.01f;
		}
		if (jumpFramesHeld == 4)
		{
			return 1.015f;
		}
		if (jumpFramesHeld == 5)
		{
			return 1.02f;
		}
		if (jumpFramesHeld == 6)
		{
			return 1.025f;
		}
		if (jumpFramesHeld == 7)
		{
			return 1.05f;
		}
		if (jumpFramesHeld == 8)
		{
			return 1.1f;
		}
		if (jumpFramesHeld == 9)
		{
			return 1.25f;
		}
		if (jumpFramesHeld >= 10)
		{
			return 1.5f;
		}
		return 0f;
	}
}
