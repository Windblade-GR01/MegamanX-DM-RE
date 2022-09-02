namespace MMXOnline;

public class StormEAirShootState : MaverickState
{
	private bool shotOnce;

	public StormEAirShootState()
		: base("air_shoot", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue)
			{
				shotOnce = true;
				maverick.playSound("tornado", forcePlay: false, sendRpc: true);
				new TornadoProj(new StormETornadoWeapon(), shootPos.Value, maverick.xDir, isStormE: true, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new MFall());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
