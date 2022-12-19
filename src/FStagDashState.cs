namespace MMXOnline;

public class FStagDashState : MaverickState
{
	private float trailTime;

	private FStagDashProj proj;

	private float chargeTime;

	public FStagDashState(float chargeTime)
		: base("dash", "")
	{
		this.chargeTime = chargeTime;
		enterSound = "fstagDash";
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (base.input.isPressed("special1", base.player))
		{
			maverick.changeState(new FStagGrabState(fromDash: true));
			return;
		}
		proj.incPos(maverick.deltaPos);
		maverick.move(new Point(maverick.xDir * 400, 0f));
		Helpers.decrementTime(ref trailTime);
		if (trailTime <= 0f)
		{
			trailTime = 0.04f;
			new FStagTrailProj(maverick.weapon, maverick.getFirstPOIOrDefault("fire_trail"), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (base.input.isPressed("dash", base.player) || stateTime > chargeTime)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
		proj = new FStagDashProj(maverick.weapon, maverick.getFirstPOIOrDefault("fire_dash"), maverick.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj.destroySelf();
	}
}
