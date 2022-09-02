using System.Collections.Generic;

namespace MMXOnline;

public class WolfSigmaHandWall : Wall
{
	public WolfSigmaHandWall(Point origin)
	{
		List<Point> points = new List<Point>
		{
			origin.addxy(-16f, -16f),
			origin.addxy(16f, -16f),
			origin.addxy(16f, 6f),
			origin.addxy(-16f, 6f)
		};
		base.name = "WolfSigmaHandWall";
		base.collider = new Collider(points, isTrigger: false, null, isClimbable: true, isStatic: true, 0, new Point(0f, 0f));
		isMoving = true;
	}
}
