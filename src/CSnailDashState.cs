namespace MMXOnline;

public class CSnailDashState : MaverickState
{
	public CSnailDashState()
		: base("dash", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null || inTransition())
		{
			return;
		}
		if (!(maverick as CrystalSnail).noShell)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		Point move = new Point(200 * maverick.xDir, 0f);
		if (maverick.grounded && Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, move.x * Global.spf * 2f, -5f);
		if (collideData != null && collideData.isSideWallHit())
		{
			maverick.changeToIdleOrFall();
			return;
		}
		maverick.move(move);
		if ((double)stateTime > 0.6 || (stateTime > 0.1f && !base.input.isHeld("dash", base.player)))
		{
			maverick.changeToIdleOrFall();
		}
	}
}
