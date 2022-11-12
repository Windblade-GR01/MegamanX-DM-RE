using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SparkMClimbState : MaverickState
{
	private Point hitPoint;

	private float climbSpeed = 100f;

	public SparkMClimbState(Point hitPoint)
		: base("climb", "")
	{
		this.hitPoint = hitPoint;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (base.input.isPressed("jump", base.player) || base.input.isPressed("down", base.player))
		{
			maverick.changeState(new MFall());
			return;
		}
		bool num = base.input.isHeld("left", base.player);
		bool rightHeld = base.input.isHeld("right", base.player);
		Point moveAmount = default(Point);
		if (num)
		{
			maverick.xDir = -1;
			moveAmount.x = (0f - climbSpeed) * Global.spf;
		}
		else if (rightHeld)
		{
			maverick.xDir = 1;
			moveAmount.x = climbSpeed * Global.spf;
		}
		if (moveAmount.x != 0f)
		{
			maverick.move(moveAmount, useDeltaTime: false);
			Point origin = maverick.pos.addxy(0f, 0f);
			Point dest = origin.addxy(0f, 0f - maverick.height - 5f);
			CollideData ceiling = Global.level.raycast(origin, dest, new List<Type> { typeof(Wall) });
			if (ceiling?.gameObject is Wall wall && !wall.topWall)
			{
				float newY = ceiling.getHitPointSafe().y + maverick.height;
				if (MathF.Abs(newY - maverick.pos.y) > 1f)
				{
					maverick.changePos(new Point(maverick.pos.x, newY));
				}
				maverick.frameSpeed = 1f;
			}
			else
			{
				maverick.changeState(new MFall());
			}
		}
		else
		{
			maverick.frameSpeed = 0f;
			maverick.frameIndex = 0;
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
		maverick.stopMoving();
		maverick.changePos(new Point(maverick.pos.x, hitPoint.y + maverick.height));
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
