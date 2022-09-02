namespace MMXOnline;

public class ChillPBurnState : MaverickState
{
	private Point pushDir;

	public ChillPBurnState()
		: base("burn")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			maverick.move(pushDir);
			if (stateTime > 0.5f)
			{
				maverick.changeState(new MIdle());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.playSound("chillpBurn", forcePlay: false, sendRpc: true);
		pushDir = new Point(-maverick.xDir * 75, 0f);
		maverick.vel.y = -100f;
	}
}
