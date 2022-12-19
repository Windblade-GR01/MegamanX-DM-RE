namespace MMXOnline;

public class FlameMOilState : MaverickState
{
	private bool once;

	public FlameMOilState()
		: base("shoot2", "")
	{
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (maverick.frameIndex == 6 && !once)
			{
				once = true;
				Point poi = maverick.getFirstPOI().Value;
				new FlameMOilProj(new FlameMOilWeapon(), poi, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new MIdle());
			}
		}
	}
}
