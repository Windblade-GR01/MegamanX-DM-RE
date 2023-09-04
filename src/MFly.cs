namespace MMXOnline;

public class MFly : MaverickState
{
	public Point flyVel;

	private float flyVelAcc = 500f;

	private float flyVelMaxSpeed = 175f;

	public MFly(string transitionSprite = "")
		: base("fly", transitionSprite)
	{
		canActAir = true;
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (Global.level.checkCollisionActor(maverick, 0f, 0f - maverick.getYMod()) != null && maverick.vel.y * maverick.getYMod() < 0f)
			{
				maverick.vel.y = 0f;
			}
			Point move = ((!(maverick is BlastHornet)) ? getMove() : getHornetMove());
			if (move.magnitude > 0f)
			{
				maverick.move(move);
			}
			if (base.input.isPressed("jump", base.player))
			{
				maverick.isFlying = false;
				maverick.changeToIdleOrFall();
			}
			else if (maverick.grounded)
			{
				landingCode();
			}
		}
	}

	public Point getHornetMove()
	{
		Point inputDir = base.input.getInputDir(base.player);
		if (inputDir.isZero())
		{
			flyVel = Point.lerp(flyVel, Point.zero, Global.spf * 5f);
		}
		else
		{
			float modifier = MathF.Clamp(flyVel.angleWith(inputDir) / 90f, 1f, 2f);
			flyVel.inc(inputDir.times(Global.spf * flyVelAcc * modifier));
			if (flyVel.magnitude > flyVelMaxSpeed)
			{
				flyVel = flyVel.normalize().times(flyVelMaxSpeed);
			}
		}
		Helpers.decrementTime(ref maverick.ammo);
		if (maverick.ammo <= 0f || maverick.gravityWellModifier > 1f)
		{
			flyVel.y = 100f;
		}
		maverick.turnToInput(base.input, base.player);
		CollideData hit = maverick.checkCollision(flyVel.x * Global.spf, flyVel.y * Global.spf);
		if (hit != null && !hit.isGroundHit())
		{
			flyVel = flyVel.subtract(flyVel.project(hit.getNormalSafe()));
		}
		return flyVel;
	}

	public Point getMove()
	{
		Point move = default(Point);
		float dPadDirX = maverick.checkXDir();
		float dPadDirY = maverick.checkYDir();

		if (dPadDirX == -1)
		{
			move.x = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed() * maverick.getAirSpeed();
			maverick.xDir = -1;
		}
		else if (dPadDirX == 1)
		{
			move.x = maverick.getRunSpeed() * maverick.getDashSpeed() * maverick.getAirSpeed();
			maverick.xDir = 1;
		}
		Helpers.decrementTime(ref maverick.ammo);
		if (maverick.ammo > 0f && maverick.gravityWellModifier <= 1f)
		{
			if (dPadDirY == -1)
			{
				if (maverick.pos.y > -5f)
				{
					move.y = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed();
				}
			}
			else if (dPadDirY == 1)
			{
				move.y = maverick.getRunSpeed() * maverick.getDashSpeed();
			}
		}
		else
		{
			move.y = maverick.getRunSpeed() * maverick.getDashSpeed();
		}
		if (!maverick.isUnderwater())
		{
			move.x *= 1.25f;
		}
		else
		{
			move.x *= 0.75f;
			move.y *= 0.75f;
			maverick.frameSpeed = 0.75f;
		}
		if (move.y != 0f)
		{
			if (sprite != "fly_fall")
			{
				sprite = "fly_fall";
				maverick.changeSpriteFromName(sprite, resetFrame: false);
			}
		}
		else if (sprite != "fly")
		{
			sprite = "fly";
			maverick.changeSpriteFromName(sprite, resetFrame: false);
		}
		return move;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
		maverick.isFlying = true;
		float flyVelX = 0f;
		if (maverick.dashSpeed > 1f)
		{
			flyVelX = maverick.deltaPos.normalize().times(flyVelMaxSpeed).x;
		}
		float flyVelY = maverick.vel.y;
		flyVel = new Point(flyVelX, flyVelY);
		if (flyVel.magnitude > flyVelMaxSpeed)
		{
			flyVel = flyVel.normalize().times(flyVelMaxSpeed);
		}
		maverick.dashSpeed = 1f;
		maverick.stopMoving();
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.stopMoving();
	}
}
