namespace MMXOnline;

public class MJump : MaverickState
{
	private new int jumpFramesHeld;

	public bool fromCling;

	public MJump()
		: base("jump", "")
	{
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
			maverick.vel.y -= Global.spf * 1250f * maverick.getYMod();
		}
		if (maverick.vel.y * maverick.getYMod() > 0f)
		{
			maverick.changeState(new MFall());
		}
		else
		{
			airCode();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
