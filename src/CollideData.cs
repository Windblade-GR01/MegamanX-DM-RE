namespace MMXOnline;

public class CollideData
{
	public Collider collider;

	public Point? vel;

	public bool isTrigger;

	public GameObject gameObject;

	public HitData hitData;

	public CollideData(Collider collider, Point? vel, bool isTrigger, GameObject gameObject, HitData hitData)
	{
		this.collider = collider;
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
}
