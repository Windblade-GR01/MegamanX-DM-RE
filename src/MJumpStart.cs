namespace MMXOnline;

public class MJumpStart : MaverickState
{
	private new float jumpFramesHeld;

	private float preJumpFramesHeld;

	private const float maxPreJumpFrames = 4f;

	private new const float maxJumpFrames = 2f;

	private float additionalJumpPower;

	public MJumpStart(float additionalJumpPower = 1f)
		: base("jump_start", "")
	{
		this.additionalJumpPower = additionalJumpPower;
	}

	public override void update()
	{
		base.update();
		if (maverick is BoomerKuwanger || (maverick is OverdriveOstrich oo && oo.deltaPos.magnitude > 100f * Global.spf) || maverick is FakeZero)
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier() * maverick.getYMod();
			maverick.changeState(new MJump());
			return;
		}
		if (maverick is NeonTiger nt && nt.isDashing)
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier() * maverick.getYMod() * 0.7f;
			NeonTPounceState jumpState = new NeonTPounceState();
			maverick.changeState(jumpState);
			return;
		}
		bool jumpHeld = base.player.input.isHeld("jump", base.player);
		if (maverick.aiBehavior != MaverickAIBehavior.Control)
		{
			jumpHeld = true;
		}
		if (jumpHeld)
		{
			preJumpFramesHeld += 1f;
			if (preJumpFramesHeld > 4f)
			{
				jumpFramesHeld += 1f;
			}
			if (maverick.isAnimOver())
			{
				maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier() * maverick.getYMod() * additionalJumpPower;
				maverick.changeState(new MJump());
			}
		}
		else
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier() * maverick.getYMod() * additionalJumpPower;
			maverick.changeState(new MJump());
		}
	}

	public new float getJumpModifier()
	{
		float minHeight = 1f;
		float maxHeight = 1.25f;
		return minHeight + (maxHeight - minHeight) * Helpers.clamp01((jumpFramesHeld + preJumpFramesHeld) / 6f);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player))
		{
			maverick.dashSpeed = 1.5f;
			if (jumpFramesHeld >= 5f)
			{
				maverick.dashSpeed = 2f;
			}
		}
	}
}
