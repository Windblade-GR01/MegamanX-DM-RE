using System.Collections.Generic;

namespace MMXOnline;

public class Wall : Geometry
{
	public bool isMoving;

	public Point deltaMove;

	public bool slippery;

	public bool isCracked;

	public bool topWall;

	public float moveX;

	public Wall()
		: base("", new List<Point>())
	{
	}

	public Wall(string name, List<Point> points)
		: base(name, points)
	{
		base.collider.isClimbable = true;
		base.collider.wallOnly = false;
	}
}
