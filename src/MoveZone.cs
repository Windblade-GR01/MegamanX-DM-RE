using System.Collections.Generic;

namespace MMXOnline;

public class MoveZone : Geometry
{
	public Point moveVel;

	public MoveZone(string name, List<Point> points, float moveVelX, float moveVelY)
		: base(name, points)
	{
		moveVel = new Point(moveVelX, moveVelY);
		base.collider.isTrigger = true;
	}
}
