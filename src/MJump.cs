namespace MMXOnline;

public class MJump : MaverickState
{
	private new int jumpFramesHeld;

	public bool fromCling;

	public MaverickState followUpAiState;

	private float wallKickMultiplier = 0.5f;

	public MJump(MaverickState followUpAiState = null, bool isWallKick = false)
		: base("jump", "")
	{
		this.followUpAiState = followUpAiState;
		if (!isWallKick) {
			wallKickMultiplier = 1;
		}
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
