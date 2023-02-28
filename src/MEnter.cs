namespace MMXOnline;

public class MEnter : MaverickState
{
	public float destY;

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
		if (maverick.pos.y >= destY)
		{
			maverick.changePos(new Point(maverick.pos.x, MathF.Ceiling(destY)));
			if (maverick is DrDoppler)
			{
				maverick.changeState(new DrDopplerUncoatState(), ignoreCooldown: true);
			}
			else
			{
				if (maverick.commandMode != (int)MaverickModeId.TagTeam) {
					landingCode();
				} else {
					maverick.changeState(new MIdle(), true);
				}
			}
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
