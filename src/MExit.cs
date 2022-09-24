namespace MMXOnline;

public class MExit : MaverickState
{
	public float destY;

	public Point destPos;

	private bool isRecall;

	public const float yPos = 164f;

	public MExit(Point destPos, bool isRecall)
		: base("exit", "")
	{
		this.destPos = destPos;
		this.isRecall = isRecall;
	}

	public override void update()
	{
		base.update();
		maverick.alpha = Helpers.clamp01(1f - stateTime * 2f);
		maverick.incPos(new Point(0f, maverick.vel.y * Global.spf));
		maverick.vel.y += 800f * Global.spf;
		if (maverick.pos.y < destY)
		{
			maverick.changePos(destPos.addxy(0f, -164f));
			if (!isRecall)
			{
				maverick.changeState(new MEnter(destPos));
			}
			else
			{
				maverick.destroySelf();
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.isFlying = false;
		maverick.useGravity = false;
		maverick.dashSpeed = 1;
		maverick.vel.x = 0f;
		maverick.vel.y = -400f;
		destY = maverick.pos.y - 164f;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.vel = default(Point);
	}
}
