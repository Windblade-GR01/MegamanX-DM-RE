namespace MMXOnline;

public class MJump : MaverickState
{
	private new int jumpFramesHeld;

	public bool fromCling;

	public MaverickState followUpAiState;

	public MJump(MaverickState followUpAiState = null)
		: base("jump", "")
	{
		this.followUpAiState = followUpAiState;
	}

	public override void update()
	{
		base.update();

		if (!base.player.input.isHeld("jump", base.player))
		{
			jumpFramesHeld = 6;
		}
		if (base.player.input.isHeld("jump", base.player) && jumpFramesHeld < 6)
		{
			jumpFramesHeld++;
			maverick.vel.y -= Global.spf * 1250f * wallKickMultiplier * maverick.getYMod();
		}
		if (maverick.vel.y * maverick.getYMod() > 0f)
		{
			maverick.changeState(followUpAiState ?? new MFall());
		}
		else
		{
			airCode();
		}
	}
}
