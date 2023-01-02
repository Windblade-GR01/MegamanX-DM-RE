namespace MMXOnline;

public class GBeetleDashState : MaverickState
{
	private float soundTime;

	private float dustTime;

	private float partTime;

	private float ftdWaitTime;

	public GBeetleDashState()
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
		if (ftdWaitTime > 0f)
		{
			tryChangeToIdle();
			return;
		}
		Helpers.decrementTime(ref soundTime);
		if (soundTime == 0f)
		{
			maverick.playSound("gbeetleDash", forcePlay: false, sendRpc: true);
			soundTime = 0.085f;
		}
		Helpers.decrementTime(ref dustTime);
		if (dustTime == 0f)
		{
			new Anim(maverick.getFirstPOIOrDefault(), "dust", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			dustTime = 0.05f;
		}
		Helpers.decrementTime(ref partTime);
		if (partTime == 0f)
		{
			Point vel = new Point(0f, -250f);
			float ttl = 0.6f;
			new Anim(maverick.getFirstPOIOrDefault(1), "gbeetle_debris", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				vel = vel,
				useGravity = true,
				ttl = ttl
			};
			partTime = 0.1f;
		}
		Point move = new Point(250 * maverick.xDir, 0f);
		if (Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null)
		{
			tryChangeToIdle();
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, move.x * Global.spf * 2f, -5f);
		if (collideData != null && collideData.isSideWallHit())
		{
			maverick.playSound("crash", forcePlay: false, sendRpc: true);
			maverick.shakeCamera(sendRpc: true);
			tryChangeToIdle();
			return;
		}
		maverick.move(move);
		if (stateTime > 1f)
		{
			tryChangeToIdle();
		}
	}

	public void tryChangeToIdle()
	{
		if (base.player.isDefenderFavored)
		{
			ftdWaitTime += Global.spf;
			if (ftdWaitTime < 0.25f)
			{
				return;
			}
		}
		maverick.changeState(new MIdle("dash_end"));
	}

	public override bool trySetGrabVictim(Character grabbed)
	{
		maverick.changeState(new GBeetleLiftState(grabbed), ignoreCooldown: true);
		return true;
	}
}
