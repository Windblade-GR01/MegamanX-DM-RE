namespace MMXOnline;

public class WSpongeUpChainLatchState : MaverickState
{
	private WSpongeUpChainProj proj;

	private float dist;

	private float distToTravel;

	public WSpongeUpChainLatchState(WSpongeUpChainProj proj)
		: base("vine_up_loop", "")
	{
		this.proj = proj;
	}

	public override void update()
	{
		base.update();
		if (proj == null || proj.destroyed)
		{
			maverick.changeToIdleOrFall();
		}
		else if (dist < distToTravel)
		{
			maverick.move(new Point(0f, -200f));
			dist += 200f * Global.spf;
			if (Global.level.checkCollisionActor(maverick, 0f, -25f) != null)
			{
				dist = distToTravel;
			}
		}
		else
		{
			maverick.changeState(new WSpongeUpChainHangState(proj));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		distToTravel = MathF.Abs(proj.pos.y - maverick.pos.y) / 2f;
		maverick.unstickFromGround();
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (!(newState is WSpongeUpChainHangState))
		{
			proj?.destroySelf();
			maverick.useGravity = true;
		}
	}
}
