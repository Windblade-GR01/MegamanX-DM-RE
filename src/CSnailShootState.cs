namespace MMXOnline;

public class CSnailShootState : MaverickState
{
	private bool shotOnce;

	public CSnailShootState()
		: base("spit", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		maverick.stopOnCeilingHit();

		if (base.player != null)
		{
			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue)
			{
				shotOnce = true;
				maverick.playSound("csnailShoot", forcePlay: false, sendRpc: true);
				new CSnailCrystalHunterProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, -1f), base.player, base.player.getNextActorNetId(), rpc: true);
				new CSnailCrystalHunterProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, -0.5f), base.player, base.player.getNextActorNetId(), rpc: true);
				new CSnailCrystalHunterProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, 0f), base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new MIdle());
			}
		}
	}
}
