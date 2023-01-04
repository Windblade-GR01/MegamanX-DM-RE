using System;

namespace MMXOnline;

public class StormEDiveState : MaverickState
{
	private Point diveVel;

	private bool reverse;

	private float incAmount;

	private bool wasPrevStateFly;

	public StormEDiveState()
		: base("dive", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (reverse)
		{
			diveVel.y -= incAmount * Global.spf;
			incAmount += Global.spf * 1500f;
			if (incAmount > 1500f)
			{
				incAmount = 1500f;
			}
			if (diveVel.y < 0f && sprite != "dive2")
			{
				sprite = "dive2";
				maverick.changeSpriteFromName(sprite, resetFrame: true);
			}
			if (diveVel.y < -250f)
			{
				diveVel.y = -250f;
			}
		}
		Point finalDiveVel = diveVel;
		if (maverick.isUnderwater())
		{
			finalDiveVel = finalDiveVel.times(0.75f);
		}
		if (maverick.pos.y <= -5f)
		{
			finalDiveVel.y = Math.Max(finalDiveVel.y, 0f);
		}
		maverick.move(finalDiveVel);
		if (maverick.grounded)
		{
			maverick.changeState(new MIdle());
			return;
		}
		CollideData hit = checkCollisionNormal(finalDiveVel.x * Global.spf, finalDiveVel.y * Global.spf);
		if (hit != null && !hit.getNormalSafe().isGroundNormal())
		{
			maverick.changeState(wasPrevStateFly ? ((MaverickState)new MFly()) : ((MaverickState)new MFall()));
		}
		else if (stateTime > 1f)
		{
			maverick.changeState(wasPrevStateFly ? ((MaverickState)new MFly()) : ((MaverickState)new MFall()));
		}
		else if (base.input.isHeld("up", base.player) && stateTime > 0.1f)
		{
			reverse = true;
		}
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
		maverick.isFlying = true;
		maverick.dashSpeed = 1;
		diveVel = new Point(maverick.xDir * 250, maverick.yDir * 250);
		maverick.playSound("stormeDive");
		incAmount = 750f;
		wasPrevStateFly = oldState is MFly;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}

	public override void onExit(MaverickState newState) {
		if (maverick.grounded) {
			maverick.useGravity = true;
			maverick.isFlying = false;
		}
		base.onExit(newState);
	}
}
