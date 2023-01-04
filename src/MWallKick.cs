namespace MMXOnline;

public class MWallKick : MaverickState
{
	public int kickDir;

	public float kickSpeed;

	public MWallKick(int kickDir, string overrideSprite = null)
		: base(overrideSprite ?? "wall_kick")
	{
		this.kickDir = kickDir;
		kickSpeed = kickDir * 150;
	}

	public override void update()
	{
		base.update();
		if (kickSpeed != 0f)
		{
			kickSpeed = Helpers.toZero(kickSpeed, 800f * Global.spf, kickDir);
			bool stopMove = false;
			if (base.player.input.isHeld("left", base.player) && !base.player.input.isHeld("right", base.player) && kickSpeed < 0f)
			{
				stopMove = true;
			}
			if (base.player.input.isHeld("right", base.player) && !base.player.input.isHeld("left", base.player) && kickSpeed > 0f)
			{
				stopMove = true;
			}
			if (!stopMove)
			{
				maverick.move(new Point(kickSpeed, 0f));
			}
		}
		airCode();
		if (maverick.vel.y > 0f)
		{
			maverick.changeState(new MFall());
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		new Anim(maverick.pos.addxy(12 * maverick.xDir, 0f), "wall_sparks", maverick.xDir, null, destroyOnEnd: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
