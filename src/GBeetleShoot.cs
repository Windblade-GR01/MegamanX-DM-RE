namespace MMXOnline;

public class GBeetleShoot : MaverickState
{
	private bool shotOnce;

	private bool isSecond;

	public GBeetleShoot(
		bool isSecond
	) : base(
		isSecond ? "attackproj2" : "attackproj", isSecond ? "attackproj2_start" : "attackproj_start"
	) {
		this.isSecond = isSecond;
		exitOnAnimEnd = true;
		superArmor = true;
	}

	public override void update()
	{
		airMove();
		attackJump();

		base.update();
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			new GBeetleBallProj(maverick.weapon, shootPos.Value, maverick.xDir, isSecond, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (!isSecond && maverick.frameIndex >= 5 && base.isAI)
		{
			maverick.changeState(new GBeetleShoot(isSecond: true));
		}
	}
}

public class GBeetleShoot1 : GBeetleShoot {
	public GBeetleShoot1() : base(false) {
	}
}

public class GBeetleShoot2 : GBeetleShoot {
	public GBeetleShoot2() : base(true) {
	}
}
