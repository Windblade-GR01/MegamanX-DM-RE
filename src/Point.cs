using System;
using System.Collections.Generic;

namespace MMXOnline;

public struct Point
{
	public float x;

	public float y;

	public static Point zero => new Point(0f, 0f);

	public float ix => MathF.Round(x);

	public float iy => MathF.Round(y);

	public float angle
	{
		get
		{
			float ang = MathF.Atan2(y, x);
			ang *= 180f / (float)Math.PI;
			if (ang < 0f)
			{
				ang += 360f;
			}
			return ang;
		}
	}

	public float magnitude
	{
		get
		{
			if (x == 0f)
			{
				return MathF.Abs(y);
			}
			if (y == 0f)
			{
				return MathF.Abs(x);
			}
			float root = x * x + y * y;
			if (root < 0f)
			{
				root = 0f;
			}
			float num = MathF.Sqrt(root);
			if (float.IsNaN(num))
			{
				throw new Exception("NAN!");
			}
			return num;
		}
	}

	public Point(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	public Point addxy(float x, float y)
	{
		return new Point(this.x + x, this.y + y);
	}

	public Point normalize()
	{
		x = Helpers.RoundEpsilon(x);
		y = Helpers.RoundEpsilon(y);
		if (x == 0f && y == 0f)
		{
			return new Point(0f, 0f);
		}
		float mag = magnitude;
		Point point = new Point(x / mag, y / mag);
		if (float.IsNaN(point.x) || float.IsNaN(point.y))
		{
			throw new Exception("NAN!");
		}
		point.x = Helpers.RoundEpsilon(point.x);
		point.y = Helpers.RoundEpsilon(point.y);
		return point;
	}

	public static Point lerp(Point a, Point b, float t)
	{
		return a.add(b.subtract(a).times(t));
	}

	public static Point moveTo(Point a, Point b, float amount)
	{
		if (a.distanceTo(b) <= amount * 2f)
		{
			return b;
		}
		return a.add(a.directionToNorm(b).times(amount));
	}

	public float dotProduct(Point other)
	{
		return x * other.x + y * other.y;
	}

	public Point project(Point other)
	{
		float dp = dotProduct(other);
		return new Point(dp / (other.x * other.x + other.y * other.y) * other.x, dp / (other.x * other.x + other.y * other.y) * other.y);
	}

	public Point leftOrRightNormal(int dir)
	{
		if (dir == 1)
		{
			return rightNormal();
		}
		return leftNormal();
	}

	public Point rightNormal()
	{
		return new Point(0f - y, x);
	}

	public Point leftNormal()
	{
		return new Point(y, 0f - x);
	}

	public float perProduct(Point other)
	{
		return dotProduct(other.rightNormal());
	}

	public Point add(Point other)
	{
		return new Point(x + other.x, y + other.y);
	}

	public void inc(Point other)
	{
		x += other.x;
		y += other.y;
	}

	public Point times(float num)
	{
		return new Point(x * num, y * num);
	}

	public Point multiply(float num)
	{
		x *= num;
		y *= num;
		return this;
	}

	public Point unitInc(float num)
	{
		return add(normalize().times(num));
	}

	public static Point createFromAngle(float angle)
	{
		float num = Helpers.cosd(angle);
		float y = Helpers.sind(angle);
		return new Point(num, y);
	}

	public float angleWith(Point other)
	{
		float ang = MathF.Atan2(other.y, other.x) - MathF.Atan2(y, x);
		ang *= 180f / (float)Math.PI;
		if (ang < 0f)
		{
			ang += 360f;
		}
		if (ang > 180f)
		{
			ang = 360f - ang;
		}
		return ang;
	}

	public Point clone()
	{
		return new Point(x, y);
	}

	public float distanceTo(Point other)
	{
		return MathF.Sqrt(MathF.Pow(other.x - x, 2) + MathF.Pow(other.y - y, 2));
	}

	public bool isZero()
	{
		if (x == 0f)
		{
			return y == 0f;
		}
		return false;
	}

	public bool isCloseToZero(float epsilon = 0.1f)
	{
		return magnitude < epsilon;
	}

	public Point subtract(Point other)
	{
		return new Point(x - other.x, y - other.y);
	}

	public Point directionTo(Point other)
	{
		return new Point(other.x - x, other.y - y);
	}

	public Point directionToNorm(Point other)
	{
		return new Point(other.x - x, other.y - y).normalize();
	}

	public bool isAngled()
	{
		if (x != 0f)
		{
			return y != 0f;
		}
		return false;
	}

	public override string ToString()
	{
		return x.ToString("0.0") + "," + y.ToString("0.0");
	}

	public static Point random(float xStart, float xEnd, float yStart, float yEnd)
	{
		return new Point(Helpers.randomRange(xStart, xEnd), Helpers.randomRange(yStart, yEnd));
	}

	public Point addRand(int xRange, int yRange)
	{
		return addxy(Helpers.randomRange(-xRange, xRange), Helpers.randomRange(-yRange, yRange));
	}

	public static Point average(List<Point> points)
	{
		if (points.Count == 0)
		{
			return default(Point);
		}
		Point sum = default(Point);
		foreach (Point point in points)
		{
			sum.inc(point);
		}
		return sum.multiply(1f / (float)points.Count);
	}

	public static float minX(List<Point> points)
	{
		float minX = float.MaxValue;
		foreach (Point point in points)
		{
			if (point.x < minX)
			{
				minX = point.x;
			}
		}
		return minX;
	}

	public static float maxX(List<Point> points)
	{
		float maxX = float.MinValue;
		foreach (Point point in points)
		{
			if (point.x > maxX)
			{
				maxX = point.x;
			}
		}
		return maxX;
	}

	public static float minY(List<Point> points)
	{
		float minY = float.MaxValue;
		foreach (Point point in points)
		{
			if (point.y < minY)
			{
				minY = point.y;
			}
		}
		return minY;
	}

	public static float maxY(List<Point> points)
	{
		float maxY = float.MinValue;
		foreach (Point point in points)
		{
			if (point.y > maxY)
			{
				maxY = point.y;
			}
		}
		return maxY;
	}

	public bool isSideways()
	{
		return MathF.Abs(x) > MathF.Abs(y);
	}

	public bool isGroundNormal()
	{
		if (y < 0f)
		{
			return MathF.Abs(y) > MathF.Abs(x);
		}
		return false;
	}

	public bool isCeilingNormal()
	{
		if (y > 0f)
		{
			return MathF.Abs(y) > MathF.Abs(x);
		}
		return false;
	}

	public bool equals(Point other)
	{
		if (x == other.x)
		{
			return y == other.y;
		}
		return false;
	}

	public Point closestPoint(List<Point> points)
	{
		if (points.Count == 0)
		{
			return this;
		}
		if (points.Count == 1)
		{
			return points[0];
		}
		Point bestPoint = this;
		float bestDist = float.MaxValue;
		foreach (Point point in points)
		{
			float dist = distanceTo(point);
			if (dist < bestDist)
			{
				bestDist = dist;
				bestPoint = point;
			}
		}
		return bestPoint;
	}

	public static Point operator+ (Point l, Point r) {
		return new Point(l.x + r.x, l.y + r.y);
	}
	public static Point operator- (Point l, Point r) {
		return new Point(l.x - r.x, l.y - r.y);
	}
	public static Point operator* (Point l, Point r) {
		return new Point(l.x * r.x, l.y * r.y);
	}
	public static Point operator/ (Point l, Point r) {
		return new Point(l.x / r.x, l.y / r.y);
	}
	public static Point operator% (Point l, Point r) {
		return new Point(l.x % r.x, l.y % r.y);
	}
	public static Point operator* (Point l, float r) {
		return new Point(l.x * r, l.y * r);
	}
}
