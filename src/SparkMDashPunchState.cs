namespace MMXOnline;

public class SparkMDashPunchState : MaverickState
{
	public float dustTime;

	public SparkMDashPunchState()
		: base("dash_punch", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		Point move = new Point(250 * maverick.xDir, 0f);
		if (Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null)
		{
			maverick.changeState(new MIdle());
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, move.x * Global.spf * 2f, -5f);
		if (collideData != null && collideData.isSideWallHit())
		{
			maverick.playSound("crash", forcePlay: false, sendRpc: true);
			maverick.shakeCamera(sendRpc: true);
			maverick.changeState(new MIdle());
			return;
		}
		maverick.move(move);
		if ((double)stateTime > 0.6)
		{
			maverick.changeState(new MIdle());
			return;
		}
		dustTime += Global.spf;
		if ((double)dustTime > 0.1)
		{
			dustTime = 0f;
			new Anim(maverick.pos.addxy(0f, -4f), "dust", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
