namespace MMXOnline;

public class LaunchOWhirlpoolState : MaverickState
{
	public bool shootOnce;

	private LaunchOWhirlpoolProj whirlpool;

	private float whirlpoolSoundTime;

	private int initYDir = 1;

	public LaunchOWhirlpoolState()
		: base("spin", "")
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
		maverick.useGravity = false;
		whirlpool = new LaunchOWhirlpoolProj(new LaunchOWhirlpoolWeapon(), maverick.pos.addxy(0f, base.isAI ? (-100) : 25), 1, base.player, base.player.getNextActorNetId(), sendRpc: true);
		maverick.playSound("launchoWhirlpool", forcePlay: false, sendRpc: true);
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (!maverick.tryMove(new Point(0f, 100 * initYDir), out var _))
		{
			if (initYDir == 1)
			{
				maverick.unstickFromGround();
			}
			initYDir *= -1;
		}
		whirlpoolSoundTime += Global.spf;
		if (whirlpoolSoundTime > 0.5f)
		{
			whirlpoolSoundTime = 0f;
			maverick.playSound("launchoWhirlpool", forcePlay: false, sendRpc: true);
		}
		if (stateTime > 2f)
		{
			maverick.changeState(new MFall());
		}
	}

	public override bool trySetGrabVictim(Character grabbed)
	{
		maverick.changeState(new LaunchODrainState(grabbed), ignoreCooldown: true);
		return true;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		whirlpool.destroySelf();
		maverick.useGravity = true;
	}
}
