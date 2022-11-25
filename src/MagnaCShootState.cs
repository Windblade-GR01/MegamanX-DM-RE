namespace MMXOnline;

public class MagnaCShootState : MaverickState
{
	private bool shotOnce;

	public MagnaCShootState()
		: base("shuriken_throw", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();

		Point? shootPos = maverick.getFirstPOI();
		Point? shootPos2 = maverick.getFirstPOI(1);
		Point? shootPos3 = maverick.getFirstPOI(2);
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			maverick.playSound("magnacShoot", forcePlay: false, sendRpc: true);
			new MagnaCShurikenProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(0f, 0f - maverick.getYMod()), base.player, base.player.getNextActorNetId(), sendRpc: true);
			new MagnaCShurikenProj(maverick.weapon, shootPos2.Value, maverick.xDir, new Point(maverick.xDir, 0f - maverick.getYMod()), base.player, base.player.getNextActorNetId(), sendRpc: true);
			new MagnaCShurikenProj(maverick.weapon, shootPos3.Value, maverick.xDir, new Point(maverick.xDir, 0f), base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
