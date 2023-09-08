namespace MMXOnline;

public class TunnelRShoot2State : MaverickState
{
	private bool shotOnce;

	private bool shotOnce2;

	private bool shotOnce3;

	public TunnelRShoot2State()
		: base("shoot3", "")
	{
		exitOnAnimEnd = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		Point? shootPos = maverick.getFirstPOI("drillbig");
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			new TunnelRTornadoFang(maverick.weapon, shootPos.Value, maverick.xDir, 0, base.player, base.player.getNextActorNetId(), sendRpc: true);
			maverick.playSound("tunnelrShoot", forcePlay: false, sendRpc: true);
		}
		Point? shootPos2 = maverick.getFirstPOI("drillfront");
		if (!shotOnce2 && shootPos2.HasValue)
		{
			shotOnce2 = true;
			new TunnelRTornadoFangDiag(maverick.weapon, shootPos2.Value, maverick.xDir * -1, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		Point? shootPos3 = maverick.getFirstPOI("drillback");
		if (!shotOnce3 && shootPos3.HasValue)
		{
			shotOnce3 = true;
			new TunnelRTornadoFangDiag(maverick.weapon, shootPos3.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
	}
}
