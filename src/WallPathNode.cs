using System;

namespace MMXOnline;

public class WallPathNode
{
	public Point point;

	public WallPathNode next;

	public Line line => new Line(point, next.point);

	public float angle => point.directionTo(next.point).angle;

	public WallPathNode(Point point)
	{
		this.point = point;
	}

	public bool isPointTooFar(Point pos, int maxDist)
	{
		float minX = Math.Min(point.x, next.point.x);
		float maxX = Math.Max(point.x, next.point.x);
		float minY = Math.Min(point.y, next.point.y);
		float maxY = Math.Max(point.y, next.point.y);
		if (pos.x < minX - (float)maxDist || pos.x > maxX + (float)maxDist || pos.y < minY - (float)maxDist || pos.y > maxY + (float)maxDist)
		{
			return true;
		}
		return false;
	}
}
