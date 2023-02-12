namespace MMXOnline;

public class DrDopplerDashState : MaverickState
{
	private Anim barrier;

	public DrDopplerDashState()
		: base("dash", "dash_start")
	{
		stopMovingOnEnter = true;
		useGravity = false;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (inTransition())
		{
			if (!once)
			{
				once = true;
				barrier = new Anim(maverick.pos, "drdoppler_barrier", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			}
			if (barrier != null)
			{
				barrier.incPos(maverick.deltaPos);
			}
			return;
		}
		if (barrier != null)
		{
			barrier.destroySelf();
			barrier = null;
		}
		if (maverick.isUnderwater())
		{
			if (!maverick.sprite.name.EndsWith("dash_water"))
			{
				maverick.changeSpriteFromName("dash_water", resetFrame: false);
			}
		}
		else if (!maverick.sprite.name.EndsWith("dash"))
		{
			maverick.changeSpriteFromName("dash", resetFrame: false);
		}
		Point move = new Point(250 * maverick.xDir, 0f);
		if (maverick.grounded && player.isSummoner() && Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null) {
			maverick.changeToIdleOrFall();
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, move.x * Global.spf * 2f, -5f);
		if (collideData != null && collideData.isSideWallHit())
		{
			maverick.changeToIdleOrFall();
			return;
		}
		maverick.move(move);
		if (stateTime > 1.25f || base.input.isPressed("dash", base.player))
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		useGravity = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		barrier?.destroySelf();
		useGravity = true;
	}
}
