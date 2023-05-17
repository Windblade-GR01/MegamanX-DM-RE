using System;

namespace MMXOnline;

public class MorphMCSpinState : MaverickState
{
	public MorphMothCocoon mmCocoon;

	private float xPushVel;

	private float shootTime;

	private float soundTime;

	public MorphMCSpinState()
		: base("spin", "")
	{
	}

	public override void update()
	{
		base.update();
		Point airMove = new Point(0f, 0f);
		genericJumpCode();
		if (!maverick.grounded)
		{
			if (Global.level.checkCollisionActor(maverick, 0f, -1f) != null && maverick.vel.y < 0f)
			{
				maverick.vel.y = 0f;
			}
			if (base.input.isHeld("left", base.player))
			{
				airMove.x = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed();
				maverick.xDir = -1;
			}
			else if (base.input.isHeld("right", base.player))
			{
				airMove.x = maverick.getRunSpeed() * maverick.getDashSpeed();
				maverick.xDir = 1;
			}
			if (airMove.magnitude > 0f)
			{
				maverick.move(airMove);
			}
		}
		Helpers.decrementTime(ref soundTime);
		if (soundTime <= 0f)
		{
			soundTime = 0.404f;
			maverick.playSound("morphmSpin", forcePlay: false, sendRpc: true);
		}
		Helpers.decrementTime(ref shootTime);
		if ((base.isAI || base.input.isHeld("shoot", base.player)) && mmCocoon.ammo > 0f && shootTime == 0f)
		{
			shootTime = 0.15f;
			Point vel = new Point(Helpers.randomRange(-75, 75), Helpers.randomRange(-300, -250));
			new MorphMCScrapProj(mmCocoon.weapon, maverick.getFirstPOIOrDefault(), MathF.Sign(vel.x), vel, 0.75f, isSuck: false, null, base.player, base.player.getNextActorNetId(), rpc: true);
			mmCocoon.ammo -= 1f;
			mmCocoon.scrapRegenTime = 0f;
		}
		float maxSpeed = 250f - MathF.Abs(airMove.x);
		if (base.input.isHeld("left", base.player))
		{
			maverick.xDir = -1;
			if (xPushVel > 0f)
			{
				xPushVel -= Global.spf * 200f;
			}
			else
			{
				xPushVel -= Global.spf * 200f;
			}
			if (xPushVel < 0f - maxSpeed)
			{
				xPushVel = 0f - maxSpeed;
			}
		}
		else if (base.input.isHeld("right", base.player))
		{
			maverick.xDir = 1;
			if (xPushVel < 0f)
			{
				xPushVel += Global.spf * 200f;
			}
			else
			{
				xPushVel += Global.spf * 200f;
			}
			if (xPushVel > maxSpeed)
			{
				xPushVel = maxSpeed;
			}
		}
		else if (Math.Abs(xPushVel) > 5f)
		{
			xPushVel = Helpers.lerp(xPushVel, 0f, Global.spf * 5f);
		}
		maverick.move(new Point(xPushVel, 0f));
		CollideData wall = checkCollisionSlide(xPushVel * Global.spf, -2f);
		if (wall != null && wall.gameObject is Wall)
		{
			xPushVel = 0f;
		}
		if (base.isAI)
		{
			if (MorphMothCocoon.getHealTarget(mmCocoon) == null && stateTime > 1f)
			{
				maverick.changeToIdleOrFall();
			}
		}
		else if (!base.input.isHeld("dash", base.player) && !base.input.isHeld("shoot", base.player))
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		mmCocoon = maverick as MorphMothCocoon;
	}
}
