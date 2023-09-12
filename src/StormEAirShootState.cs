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
		maverick.stopOnCeilingHit();

		if (base.player != null)
		{
			if (!maverick.isFlying) {
				airMove();
				attackJump();
			}

			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue)
			{
				shotOnce = true;
				maverick.playSound("tornado", forcePlay: false, sendRpc: true);
				new TornadoProj(new StormETornadoWeapon(), shootPos.Value, maverick.xDir, isStormE: true, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
			if (maverick.isAnimOver())
			{
				if (maverick.isFlying && maverick.ctfFlag == null) {
					maverick.changeState(new MFly());
				} else {
					maverick.changeState(new MFall());
				}
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (maverick.isFlying) {
			maverick.useGravity = false;
		}
	}

	public override void onExit(MaverickState newState)
	{
		maverick.useGravity = true;
		base.onExit(newState);
	}
}
