using System;

namespace MMXOnline;

public struct Line
{
	public Point point1;

	public Point point2;

	public float x1 => point1.x;

	public float y1 => point1.y;

	public float x2 => point2.x;

	public float y2 => point2.y;

	public float slope
	{
		get
		{
			if (x1 == x2)
			{
				return float.NaN;
			}
			return (y1 - y2) / (x1 - x2);
		}
	}

	public float yInt
	{
		get
		{
			if (x1 == x2)
			{
				if (y1 != 0f)
				{
					return float.NaN;
				}
				return 0f;
			}
			if (y1 == y2)
			{
				return y1;
			}
			return y1 - slope * x1;
		}
	}

	public float xInt
	{
		get
		{
			if (y1 == y2)
			{
				if (x1 != 0f)
				{
					return float.NaN;
				}
				return 0f;
			}
			if (x1 == x2)
			{
				return x1;
			}
			return -1f * (slope * x1 - y1) / slope;
		}
	}

	public Line(Point point1, Point point2)
	{
		this.point1 = point1;
		this.point2 = point2;
	}

	public bool onSegment(Point p, Point q, Point r)
	{
		if (q.x <= Math.Max(p.x, r.x) && q.x >= Math.Min(p.x, r.x) && q.y <= Math.Max(p.y, r.y) && q.y >= Math.Min(p.y, r.y))
		{
			return true;
		}
		return false;
	}

	public int orientation(Point p, Point q, Point r)
	{
		float val = (q.y - p.y) * (r.x - q.x) - (q.x - p.x) * (r.y - q.y);
		if (val == 0f)
		{
			return 0;
		}
		if (!(val > 0f))
		{
			return 2;
		}
		return 1;
	}

	public LineIntersectionResult checkLineIntersection(float line1StartX, float line1StartY, float line1EndX, float line1EndY, float line2StartX, float line2StartY, float line2EndX, float line2EndY)
	{
		LineIntersectionResult lineIntersectionResult = default(LineIntersectionResult);
		lineIntersectionResult.x = null;
		lineIntersectionResult.y = null;
		lineIntersectionResult.onLine1 = false;
		lineIntersectionResult.onLine2 = false;
		LineIntersectionResult result = lineIntersectionResult;
		float denominator = (line2EndY - line2StartY) * (line1EndX - line1StartX) - (line2EndX - line2StartX) * (line1EndY - line1StartY);
		if (denominator == 0f)
		{
			return result;
		}
		float a = line1StartY - line2StartY;
		float b = line1StartX - line2StartX;
		float numerator1 = (line2EndX - line2StartX) * a - (line2EndY - line2StartY) * b;
		float num = (line1EndX - line1StartX) * a - (line1EndY - line1StartY) * b;
		a = numerator1 / denominator;
		b = num / denominator;
		result.x = line1StartX + a * (line1EndX - line1StartX);
		result.y = line1StartY + a * (line1EndY - line1StartY);
		if (a > 0f && a < 1f)
		{
			result.onLine1 = true;
		}
		if (b > 0f && b < 1f)
		{
			result.onLine2 = true;
		}
		return result;
	}

	public Point? getIntersectPoint(Line other)
	{
		bool doesIntersect = false;
		Point? coincidePoint = null;
		Point p1 = point1;
		Point q1 = point2;
		Point p2 = other.point1;
		Point q2 = other.point2;
		int num = orientation(p1, q1, p2);
		int o2 = orientation(p1, q1, q2);
		int o3 = orientation(p2, q2, p1);
		int o4 = orientation(p2, q2, q1);
		if (num != o2 && o3 != o4)
		{
			doesIntersect = true;
		}
		if (num == 0 && onSegment(p1, p2, q1))
		{
			coincidePoint = p2;
		}
		else if (o2 == 0 && onSegment(p1, q2, q1))
		{
			coincidePoint = q2;
		}
		else if (o3 == 0 && onSegment(p2, p1, q2))
		{
			coincidePoint = p1;
		}
		else if (o4 == 0 && onSegment(p2, q1, q2))
		{
			coincidePoint = q1;
		}
		if (coincidePoint.HasValue)
		{
			doesIntersect = true;
		}
		if (!doesIntersect)
		{
			return null;
		}
		if (coincidePoint.HasValue)
		{
			return coincidePoint;
		}
		LineIntersectionResult intersection = checkLineIntersection(x1, y1, x2, y2, other.x1, other.y1, other.x2, other.y2);
		if (intersection.x.HasValue && intersection.y.HasValue)
		{
			return new Point(intersection.x.Value, intersection.y.Value);
		}
		return new Point((x1 + x2) / 2f, (y1 + y2) / 2f);
	}

	public override string ToString()
	{
		return point1.ToString() + " " + point2.ToString();
	}

	public bool equals(Line other)
	{
		if (!point1.equals(other.point1) || !point2.equals(other.point2))
		{
			if (point1.equals(other.point2))
			{
				return point2.equals(other.point1);
			}
			return false;
		}
		return true;
	}

	public Point closestPointOnLine(Point pos)
	{
		return FindNearestPointOnLine(point1, point2, pos);
	}

	private Point FindNearestPointOnLine(Point origin, Point end, Point point)
	{
		Point heading = end.subtract(origin);
		float magnitudeMax = heading.magnitude;
		heading = heading.normalize();
		float dotP = point.subtract(origin).dotProduct(heading);
		dotP = Math.Clamp(dotP, 0f, magnitudeMax);
		return origin.add(heading.times(dotP));
	}
}
