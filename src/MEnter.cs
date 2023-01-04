namespace MMXOnline;

public class MEnter : MaverickState
{
	public float destY;

	private float dopplerWaitTime;

	public MEnter(Point destPos)
		: base("enter", "")
	{
		destY = destPos.y;
	}

	public override void update()
	{
		base.update();
		maverick.alpha = Helpers.clamp01(stateTime * 2f);
		maverick.incPos(new Point(0f, maverick.vel.y * Global.spf));
		maverick.vel.y += 800f * Global.spf;
		if (!(maverick.pos.y >= destY))
		{
			return;
		}
		maverick.changePos(new Point(maverick.pos.x, destY));
		if (maverick is DrDoppler)
		{
			dopplerWaitTime += Global.spf;
			if (dopplerWaitTime > 0.15f)
			{
				if (!once)
				{
					once = true;
					new Anim(maverick.getFirstPOIOrDefault(), "drdoppler_coat", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true).vel = new Point(maverick.xDir * 50, 0f);
					maverick.changeSpriteFromName("uncoat", resetFrame: true);
				}
				else if (maverick.isAnimOver())
				{
					landingCode();
				}
			}
		}
		else
		{
			landingCode();
		}
	}

	public Point getDestPos()
	{
		return new Point(maverick.pos.x, destY);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.isFlying = false;
		maverick.useGravity = false;
		maverick.dashSpeed = 1;
		maverick.alpha = 0f;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.alpha = 1f;
	}
}
