using System.Collections.Generic;

namespace MMXOnline;

public class Wall : Geometry
{
	public bool isMoving;

	public Point deltaMove;

	public bool slippery;

	public bool isCracked;

	public bool topWall;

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

	public void move(Point newOrigin)
	{
		Point oldPos = base.collider.shape.points[0];
		Global.level.removeGameObject(this);
		List<Point> points = new List<Point>();
		points.Add(newOrigin.addxy(-16f, -5f));
		points.Add(newOrigin.addxy(16f, -5f));
		points.Add(newOrigin.addxy(16f, 5f));
		points.Add(newOrigin.addxy(-16f, 5f));
		base.collider._shape = new Shape(points);
		Global.level.addGameObject(this);
		Point newPos = base.collider.shape.points[0];
		deltaMove = new Point(newPos.x - oldPos.x, newPos.y - oldPos.y);
	}
}
