namespace MMXOnline;

public class OverdriveOShoot2State : MaverickState
{
	private bool shotOnce;

	public OverdriveOShoot2State()
		: base("attack2", "")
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
			maverick.playSound("overdriveoShoot2", forcePlay: false, sendRpc: true);
			new OverdriveOSonicSlicerUpProj(maverick.weapon, shootPos.Value, 0, base.player, base.player.getNextActorNetId(), rpc: true);
			new OverdriveOSonicSlicerUpProj(maverick.weapon, shootPos.Value, 1, base.player, base.player.getNextActorNetId(), rpc: true);
			new OverdriveOSonicSlicerUpProj(maverick.weapon, shootPos.Value, 2, base.player, base.player.getNextActorNetId(), rpc: true);
			new OverdriveOSonicSlicerUpProj(maverick.weapon, shootPos.Value, 3, base.player, base.player.getNextActorNetId(), rpc: true);
			new OverdriveOSonicSlicerUpProj(maverick.weapon, shootPos.Value, 4, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
