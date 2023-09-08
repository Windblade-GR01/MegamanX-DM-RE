namespace MMXOnline;

public class TSeahorseShoot2State : MaverickState
{
	private bool shotOnce;

	public TSeahorseShoot2State()
		: base("shoot2", "")
	{
		exitOnAnimEnd = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			maverick.playSound("acidBurst", forcePlay: false, sendRpc: true);
			new TSeahorseAcid2Proj(maverick.weapon, shootPos.Value, maverick.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
			new TSeahorseAcid2Proj(maverick.weapon, shootPos.Value, maverick.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
		}
	}
}
