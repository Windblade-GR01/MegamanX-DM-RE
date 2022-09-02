using System;
using System.Collections.Generic;

namespace MMXOnline;

public struct Rect
{
	public float x1;

	public float y1;

	public float x2;

	public float y2;

	public Rect(float x1, float y1, float x2, float y2)
	{
		this.x1 = x1;
		this.y1 = y1;
		this.x2 = x2;
		this.y2 = y2;
	}

	public static Rect createFromWH(float x1, float y1, float w, float h)
	{
		return new Rect(x1, y1, x1 + w, y1 + h);
	}

	public Rect(Point topLeft, Point botRight)
	{
		x1 = topLeft.x;
		y1 = topLeft.y;
		x2 = botRight.x;
		y2 = botRight.y;
	}

	public float w()
	{
		return Math.Abs(x2 - x1);
	}

	public float h()
	{
		return Math.Abs(y2 - y1);
	}

	public float area()
	{
		return w() * h();
	}

	public Point center()
	{
		return new Point((x1 + x2) / 2f, (y1 + y2) / 2f);
	}

	public string toString()
	{
		return x1 + ", " + y1 + ", " + x2 + ", " + y2;
	}

	public List<Point> getPoints()
	{
		return new List<Point>
		{
			new Point(x1, y1),
			new Point(x2, y1),
			new Point(x2, y2),
			new Point(x1, y2)
		};
	}

	public Shape getShape()
	{
		return new Shape(getPoints());
	}

	public bool overlaps(Rect other)
	{
		if (x1 > other.x2 || other.x1 > x2)
		{
			return false;
		}
		if (y1 > other.y2 || other.y1 > y2)
		{
			return false;
		}
		return true;
	}

	public bool containsPoint(Point point)
	{
		if (point.x > x1 && point.x < x2 && point.y > y1)
		{
			return point.y < y2;
		}
		return false;
	}
}
