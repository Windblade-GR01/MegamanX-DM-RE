namespace MMXOnline;

public class GBeetleShoot : MaverickState
{
	private bool shotOnce;

	private bool isSecond;

	public GBeetleShoot(bool isSecond)
		: base(isSecond ? "attackproj2" : "attackproj", isSecond ? "attackproj2_start" : "attackproj_start")
	{
		this.isSecond = isSecond;
		exitOnAnimEnd = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			new GBeetleBallProj(maverick.weapon, shootPos.Value, maverick.xDir, isSecond, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (!isSecond && maverick.frameIndex >= 5 && (base.isAI || base.input.isPressed("shoot", base.player)))
		{
			maverick.changeState(new GBeetleShoot(isSecond: true));
		}
	}
}
