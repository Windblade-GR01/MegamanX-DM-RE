namespace MMXOnline;

public class WSpongeUpChainHangState : MaverickState
{
	private WSpongeUpChainProj proj;

	public WSpongeUpChainHangState(WSpongeUpChainProj proj)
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
			return;
		}
		if (base.player.input.isPressed("jump", base.player))
		{
			maverick.changeToIdleOrFall();
			return;
		}
		if (base.player.input.isPressed("special1", base.player))
		{
			maverick.changeState(new WSpongeHangSeedThrowState(proj, "special1"));
			return;
		}
		CollideData hit2;
		if (base.player.input.isPressed("left", base.player) && maverick.xDir == 1)
		{
			maverick.xDir = -1;
			if (!maverick.tryMoveExact(new Point(maverick.xDir * 17, 0f), out hit2))
			{
				maverick.xDir = 1;
			}
		}
		else if (base.player.input.isPressed("right", base.player) && maverick.xDir == -1)
		{
			maverick.xDir = 1;
			if (!maverick.tryMoveExact(new Point(maverick.xDir * 17, 0f), out hit2))
			{
				maverick.xDir = -1;
			}
		}
		Point moveAmount = new Point(0f, 0f);
		if (base.player.input.isHeld("up", base.player) && maverick.pos.y - proj.pos.y > 70f)
		{
			moveAmount.y = -1f;
		}
		else if (base.player.input.isHeld("down", base.player) && maverick.pos.y - proj.pos.y < 200f)
		{
			moveAmount.y = 1f;
		}
		maverick.tryMove(moveAmount.times(200f), out var hit);
		if (hit?.gameObject is Wall)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (!(newState is WSpongeHangSeedThrowState))
		{
			proj?.destroySelf();
			maverick.useGravity = true;
		}
	}
}
