namespace MMXOnline;

public class CrushCDashState : MaverickState
{
	private float dustTime;

	public CrushCDashState()
		: base("dash", "dash_start")
	{
	}

	public override void update()
	{
		base.update();
		if (inTransition())
		{
			return;
		}
		Helpers.decrementTime(ref dustTime);
		if (dustTime == 0f)
		{
			new Anim(maverick.pos.addxy(-maverick.xDir * 10, 0f), "dust", maverick.xDir, null, destroyOnEnd: true);
			dustTime = 0.075f;
		}
		if (!base.player.ownedByLocalPlayer)
		{
			return;
		}
		Point move = new Point(150 * maverick.xDir, 0f);
		if (Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		maverick.move(move);
		if (isHoldStateOver(0.25f, 1f, 0.75f, "dash"))
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override bool trySetGrabVictim(Character grabbed)
	{
		maverick.changeState(new CrushCGrabState(grabbed));
		return true;
	}
}
