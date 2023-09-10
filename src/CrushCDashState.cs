namespace MMXOnline;

public class CrushCDashState : MaverickState
{
	private float dustTime;

	private float ftdWaitTime;

	public CrushCDashState()
		: base("dash", "dash_start")
	{
	}

	public override void update()
	{
		base.update();
		attackJump();
		airControl();
		if (inTransition())
		{
			return;
		}
		if (ftdWaitTime > 0f)
		{
			tryChangeToIdleOrFall();
			return;
		}
		Helpers.decrementTime(ref dustTime);
		if (maverick.grounded && dustTime <= 0f)
		{
			new Anim(maverick.pos.addxy(-maverick.xDir * 10, 0f), "dust", maverick.xDir, null, destroyOnEnd: true);
			dustTime = 0.075f;
		}
		if (!base.player.ownedByLocalPlayer)
		{
			return;
		}
		Point move = new Point(204 * maverick.xDir, 0f);
		if (maverick.grounded && Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null) {
			tryChangeToIdleOrFall();
			return;
		}
		maverick.move(move);
		if (isHoldStateOver(0.25f, 1f, 0.75f, "dash"))
		{
			tryChangeToIdleOrFall();
		}
	}

	public void tryChangeToIdleOrFall()
	{
		if (base.player.isDefenderFavored)
		{
			ftdWaitTime += Global.spf;
			if (ftdWaitTime < 0.25f)
			{
				return;
			}
		}
		maverick.changeToIdleOrFall();
	}

	public override bool trySetGrabVictim(Actor grabbed)
	{
		maverick.changeState(new CrushCGrabState(grabbed));
		return true;
	}
}
