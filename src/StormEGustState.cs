namespace MMXOnline;

public class StormEGustState : MaverickState
{
	private float soundTime = 0.5f;

	private float gustTime;

	public StormEGustState()
		: base("flap", "")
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
		if (base.player == null)
		{
			return;
		}
		soundTime += Global.spf;
		if (soundTime > 0.4f)
		{
			soundTime = 0f;
			if (!maverick.isUnderwater())
			{
				maverick.playSound("stormeFlap", forcePlay: false, sendRpc: true);
			}
		}
		gustTime += Global.spf;
		if (gustTime > 0.1f)
		{
			gustTime = 0f;
			float randX = maverick.pos.x + (float)(maverick.xDir * Helpers.randomRange(0, 65));
			new StormEGustProj(pos: new Point(randX, maverick.pos.y), weapon: new StormEGustWeapon(), xDir: maverick.xDir, player: base.player, netProjId: base.player.getNextActorNetId(), rpc: true);
		}
		if (base.isAI)
		{
			if (stateTime > 4f)
			{
				maverick.changeState(new MIdle());
			}
		}
		else if (!base.input.isHeld("dash", base.player))
		{
			maverick.changeState(new MIdle());
		}
	}
}
