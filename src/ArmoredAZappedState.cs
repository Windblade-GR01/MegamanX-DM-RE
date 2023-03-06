namespace MMXOnline;

public class ArmoredAZappedState : MaverickState
{
	private Point pushDir;

	public ArmoredAZappedState()
		: base("zapped", "")
	{
		canEnterSelf = false;
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (stateTime < 0.33f)
			{
				maverick.move(pushDir);
			}
			if (stateTime > 1f)
			{
				//(maverick as ArmoredArmadillo).removeArmor(playAnim: true);
				maverick.changeState(new MIdle());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.playSound("armoredaZap", forcePlay: false, sendRpc: true);
		pushDir = new Point(-maverick.xDir * 75, 0f);
		maverick.vel.y = -100f;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		/*
		if (maverick is ArmoredArmadillo aa && !aa.noArmor)
		{
			aa.removeArmor(playAnim: true);
		}
		*/
	}
}
