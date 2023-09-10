namespace MMXOnline;

public class FStagShoot : MaverickState
{
	private bool shotOnce;

	private FStagFireballProj fireball;

	private bool isSecond;

	public FStagShoot(bool isSecond)
		: base(isSecond ? "punch2" : "punch", "")
	{
		this.isSecond = isSecond;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		maverick.stopOnCeilingHit();

		Point? shootPos = (maverick as FlameStag).getAttackPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			fireball = new FStagFireballProj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (fireball != null)
		{
			if (!fireball.launched) {
				fireball.xDir = maverick.xDir;
			}
			if (shootPos.HasValue)
			{
				fireball.changePos(shootPos.Value);
			}
			if (!isSecond)
			{
				if (maverick.frameIndex >= 8 && !fireball.launched)
				{
					fireball.launched = true;
					fireball.vel = new Point(fireball.xDir * 350, 50f);
					maverick.playSound("fstagShoot", forcePlay: false, sendRpc: true);
				}
			}
			else if (maverick.frameIndex >= 6 && !fireball.launched)
			{
				fireball.launched = true;
				fireball.vel = new Point(fireball.xDir * 350, -50f);
				maverick.playSound("fstagShoot", forcePlay: false, sendRpc: true);
			}
		}
		if (maverick.commandMode != (int)MaverickModeId.Summoner &&
			maverick.frameIndex >= 8 &&
			(base.isAI || base.input.isPressed("shoot", base.player))
		) {
			maverick.changeState(new FStagShoot(isSecond: !isSecond));
		}
		else if (maverick.isAnimOver())
		{
			if (maverick is FlameStag stag) {
				if (stag.summonerShotNum == 0) { stag.summonerShotNum = 1; }
				else { stag.summonerShotNum = 0; }
			}
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (fireball != null && fireball.vel.isZero())
		{
			fireball.destroySelf();
		}
	}
}
