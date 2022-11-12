namespace MMXOnline;

public class MWallSlide : MaverickState
{
	public int wallDir;

	public float dustTime;

	public Wall wall;

	public MWallSlide(int wallDir, Wall wall)
		: base("wall_slide")
	{
		this.wallDir = wallDir;
		this.wall = wall;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void update()
	{
		base.update();
		if (maverick.grounded)
		{
			maverick.changeState(new MIdle());
			return;
		}
		if (base.input.isPressed("jump", base.player))
		{
			maverick.vel.y = 0f - maverick.getJumpPower();
			maverick.changeState(new MWallKick(wallDir * -1));
			return;
		}
		if (base.input.isPressed("dash", base.player))
		{
			if (maverick is Velguarder)
			{
				maverick.changeState(new VelGPounceState());
				maverick.vel.y = (0f - maverick.getJumpPower()) * 0.75f;
				maverick.xDir *= -1;
			}
			else if (maverick is FlameStag)
			{
				maverick.changeState(new FStagWallDashState());
				if (!base.input.isHeld("down", base.player))
				{
					maverick.vel.y = (0f - maverick.getJumpPower()) * 1.5f;
				}
				else
				{
					maverick.incPos(new Point(-wallDir * 5, 0f));
				}
				maverick.xDir *= -1;
			}
			return;
		}
		maverick.useGravity = false;
		maverick.vel.y = 0f;
		if ((double)stateTime > 0.15)
		{
			if (!((wallDir == -1) ? base.input.isHeld("left", base.player) : base.input.isHeld("right", base.player)) || Global.level.checkCollisionActor(maverick, wallDir, 0f) == null)
			{
				maverick.changeState(new MFall());
			}
			maverick.move(new Point(0f, 100f));
		}
		dustTime += Global.spf;
		if ((double)stateTime > 0.2 && (double)dustTime > 0.1)
		{
			dustTime = 0f;
			new Anim(maverick.pos.addxy(maverick.xDir * 12, 0f), "dust", maverick.xDir, null, destroyOnEnd: true);
		}
	}

	public override void onExit(MaverickState newState)
	{
		maverick.useGravity = true;
		base.onExit(newState);
	}
}
