using SFML.Graphics;

namespace MMXOnline;

public class CollideData
{
	public Collider myCollider;

	public Collider otherCollider;

	public GameObject gameObject;

	public Point? vel;

	public bool isTrigger;

	public HitData hitData;

	public CollideData(Collider myCollider, Collider otherCollider, Point? vel, bool isTrigger, GameObject gameObject, HitData hitData)
	{
		this.myCollider = myCollider;
		this.otherCollider = otherCollider;
		this.vel = vel;
		this.isTrigger = isTrigger;
		this.gameObject = gameObject;
		this.hitData = hitData;
	}

	public Point getHitPointSafe()
	{
		HitData obj = hitData;
		if (obj != null && obj.hitPoint.HasValue)
		{
			return hitData.hitPoint.Value;
		}
		if (gameObject is Actor actor)
		{
			return actor.pos;
		}
		return default(Point);
	}

	public Point getNormalSafe()
	{
		HitData obj = hitData;
		if (obj != null && obj.normal.HasValue)
		{
			return hitData.normal.Value;
		}
		return new Point(0f, -1f);
	}

	public bool isSideWallHit()
	{
		if (gameObject is Wall)
		{
			HitData obj = hitData;
			if (obj != null && obj.normal.HasValue)
			{
				return hitData.normal.Value.isSideways();
			}
		}
		return false;
	}

	public bool isCeilingHit()
	{
		if (gameObject is Wall)
		{
			HitData obj = hitData;
			if (obj != null && obj.normal.HasValue)
			{
				return hitData.normal.Value.isCeilingNormal();
			}
		}
		return false;
	}

	public bool isGroundHit()
	{
		if (gameObject is Wall)
		{
			HitData obj = hitData;
			if (obj != null && obj.normal.HasValue)
			{
				return hitData.normal.Value.isGroundNormal();
			}
		}
		return false;
	}

	public bool isMovingPlatformHit()
	{
		if (gameObject is Wall wall)
		{
			return wall.isMoving;
		}
		return false;
	}

	public void drawNormal()
	{
		Point origin = getHitPointSafe();
		Point normal = getNormalSafe();
		Global.level.debugDrawCalls.Add(delegate
		{
			DrawWrappers.DrawDebugDot(origin.x, origin.y, Color.Red);
			DrawWrappers.DrawLine(origin.x, origin.y, origin.x + normal.x * 10f, origin.y + normal.y * 10f, Color.Red, 1f, 1000000L);
		});
	}
}
