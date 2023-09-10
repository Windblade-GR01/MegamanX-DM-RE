namespace MMXOnline;

public class OverdriveOShootState : MaverickState
{
	private bool shotOnce;

	public OverdriveOShootState()
		: base("attack", "")
	{
	}

	public override void update()
	{
		base.update();
		airControl();
		attackJump();
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			maverick.playSound("overdriveoShoot", forcePlay: false, sendRpc: true);
			new OverdriveOSonicSlicerProj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
