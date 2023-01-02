using System.Collections.Generic;

namespace MMXOnline;

public struct Shape
{
	public List<Point> points;

	public List<Point> normals;

	public float minX;

	public float minY;

	public float maxX;

	public float maxY;

	public Shape(List<Point> points, List<Point> normals = null)
	{
		minX = float.MaxValue;
		minY = float.MaxValue;
		maxX = float.MinValue;
		maxY = float.MinValue;
		this.points = points;
		bool isNormalsSet = true;
		if (normals == null)
		{
			normals = new List<Point>();
			isNormalsSet = false;
		}
		for (int i = 0; i < this.points.Count; i++)
		{
			Point p1 = this.points[i];
			Point p2 = ((i == this.points.Count - 1) ? this.points[0] : this.points[i + 1]);
			if (!isNormalsSet)
			{
				normals.Add(new Point(p2.x - p1.x, p2.y - p1.y).leftNormal().normalize());
			}
			if (p1.x < minX)
			{
				minX = p1.x;
			}
			if (p1.y < minY)
			{
				minY = p1.y;
			}
			if (p1.x > maxX)
			{
				maxX = p1.x;
			}
			if (p1.y > maxY)
			{
				maxY = p1.y;
			}
		}
		this.normals = normals;
	}

	public Rect? getNullableRect()
	{
		if (points.Count != 4)
		{
			return null;
		}
		if (isRect())
		{
			return new Rect(points[0], points[2]);
		}
		return null;
	}

	public bool isRect()
	{
		if (points.Count != 4)
		{
			return false;
		}
		if (points[0].x == points[3].x && points[1].x == points[2].x && points[0].y == points[1].y && points[2].y == points[3].y)
		{
			return true;
		}
		return false;
	}

	public Rect getRect()
	{
		return new Rect(points[0], points[2]);
	}

	public List<Line> getLines()
	{
		List<Line> lines = new List<Line>();
		for (int i = 0; i < points.Count; i++)
		{
			int next = i + 1;
			if (next >= points.Count)
			{
				next = 0;
			}
			lines.Add(new Line(points[i], points[next]));
		}
		return lines;
	}

	public List<Point> getNormals()
	{
		return normals;
	}

	public bool intersectsLine(Line line)
	{
		foreach (Line line2 in getLines())
		{
			if (line2.getIntersectPoint(line).HasValue)
			{
				return true;
			}
		}
		return false;
	}

	public List<CollideData> getLineIntersectCollisions(Line line)
	{
		List<CollideData> collideDatas = new List<CollideData>();
		List<Line> lines = getLines();
		List<Point> normals = getNormals();
		for (int i = 0; i < lines.Count; i++)
		{
			Line myLine = lines[i];
			Point? point = myLine.getIntersectPoint(line);
			if (point.HasValue)
			{
				Point normal = normals[i];
				CollideData collideData = new CollideData(null, null, null, isTrigger: false, null, new HitData(normal, new List<Point> { point.Value }, new List<Line> { myLine }));
				collideDatas.Add(collideData);
			}
		}
		return collideDatas;
	}

	public HitData intersectsShape(Shape other, Point? vel = null)
	{
		Global.collisionCalls++;
		bool pointOutside = false;
		foreach (Point point2 in points)
		{
			if (!other.containsPoint(point2))
			{
				pointOutside = true;
				break;
			}
		}
		bool pointOutside2 = false;
		foreach (Point point in other.points)
		{
			if (!containsPoint(point))
			{
				pointOutside2 = true;
				break;
			}
		}
		if (!pointOutside || !pointOutside2)
		{
			return new HitData(null, null);
		}
		List<Line> hitLines = new List<Line>();
		List<Line> lines3 = getLines();
		List<Line> lines2 = other.getLines();
		List<Point> hitNormals = new List<Point>();
		List<Point> hitPoints = new List<Point>();
		foreach (Line line1 in lines3)
		{
			List<Point> normals = other.getNormals();
			for (int i = 0; i < lines2.Count; i++)
			{
				Line line2 = lines2[i];
				Point? hitPoint = line1.getIntersectPoint(line2);
				if (hitPoint.HasValue)
				{
					hitNormals.Add(normals[i]);
					hitPoints.Add(hitPoint.Value);
					hitLines.Add(line2);
				}
			}
		}
		if (hitNormals.Count == 0)
		{
			return null;
		}
		if (vel.HasValue)
		{
			foreach (Point normal in hitNormals)
			{
				if (vel.Value.times(-1f).angleWith(normal) < 90f)
				{
					return new HitData(normal, hitPoints, hitLines);
				}
			}
		}
		if (hitNormals.Count > 0)
		{
			return new HitData(hitNormals[0], hitPoints, hitLines);
		}
		return null;
	}

	public bool containsPoint(Point point)
	{
		Rect? rect = getNullableRect();
		if (rect.HasValue)
		{
			return rect.Value.containsPoint(point);
		}
		float x = point.x;
		float y = point.y;
		List<Point> vertices = points;
		bool inside = false;
		int i = 0;
		int j = vertices.Count - 1;
		while (i < vertices.Count)
		{
			float xi = vertices[i].x;
			float yi = vertices[i].y;
			float xj = vertices[j].x;
			float yj = vertices[j].y;
			if (yi > y != yj > y && x < (xj - xi) * (y - yi) / (yj - yi) + xi)
			{
				inside = !inside;
			}
			j = i++;
		}
		return inside;
	}

	public Point? getIntersectPoint(Point point, Point dir)
	{
		if (containsPoint(point))
		{
			return point;
		}
		List<Point> intersections = new List<Point>();
		Line pointLine = new Line(point, point.add(dir));
		foreach (Line line in getLines())
		{
			Point? intersectPoint = line.getIntersectPoint(pointLine);
			if (intersectPoint.HasValue)
			{
				intersections.Add(intersectPoint.Value);
			}
		}
		if (intersections.Count == 0)
		{
			return null;
		}
		float minDist = float.MaxValue;
		Point? bestPoint = null;
		foreach (Point intersection in intersections)
		{
			float dist = intersection.distanceTo(point);
			if (dist < minDist)
			{
				minDist = dist;
				bestPoint = intersection;
			}
		}
		return bestPoint;
	}

	public float[] minMaxDotProd(Point normal)
	{
		float? min = null;
		float? max = null;
		foreach (Point point in points)
		{
			float dp = point.dotProduct(normal);
			if (!min.HasValue || dp < min)
			{
				min = dp;
			}
			if (!max.HasValue || dp > max)
			{
				max = dp;
			}
		}
		return new float[2] { min.Value, max.Value };
	}

	public Point? checkNormal(Shape other, Point normal)
	{
		float[] aMinMax = minMaxDotProd(normal);
		float[] bMinMax = other.minMaxDotProd(normal);
		float overlap = 0f;
		if (aMinMax[0] > bMinMax[0] && aMinMax[1] < bMinMax[1])
		{
			overlap = aMinMax[1] - aMinMax[0];
		}
		if (bMinMax[0] > aMinMax[0] && bMinMax[1] < aMinMax[1])
		{
			overlap = bMinMax[1] - bMinMax[0];
		}
		if (overlap > 0f)
		{
			float mins = bMinMax[0] - aMinMax[0];
			float maxs = bMinMax[1] - aMinMax[1];
			if (mins <= 0f)
			{
				mins = float.MaxValue;
			}
			if (maxs <= 0f)
			{
				maxs = float.MaxValue;
			}
			if (mins == float.MaxValue && maxs == float.MaxValue)
			{
				return null;
			}
			overlap = ((!(mins < maxs)) ? (overlap + maxs) : (overlap + mins));
			return normal.times(overlap);
		}
		if (aMinMax[0] <= bMinMax[1] && aMinMax[1] >= bMinMax[0])
		{
			return normal.times(bMinMax[1] - aMinMax[0]);
		}
		return null;
	}

	public Point? getMinTransVector(Shape b)
	{
		Global.collisionCalls++;
		List<Point> correctionVectors = new List<Point>();
		List<Point> list = getNormals();
		List<Point> bNormals = b.getNormals();
		foreach (Point normal2 in list)
		{
			Point? result2 = checkNormal(b, normal2);
			if (result2.HasValue)
			{
				correctionVectors.Add(result2.Value);
			}
		}
		foreach (Point normal in bNormals)
		{
			Point? result = checkNormal(b, normal);
			if (result.HasValue)
			{
				correctionVectors.Add(result.Value);
			}
		}
		if (correctionVectors.Count > 0)
		{
			float minMag = float.MaxValue;
			Point? bestPoint = null;
			{
				foreach (Point correctionVector in correctionVectors)
				{
					float magnitude = correctionVector.magnitude;
					if (magnitude < minMag)
					{
						minMag = magnitude;
						bestPoint = correctionVector;
					}
				}
				return bestPoint;
			}
		}
		return null;
	}

	public Point? getMinTransVectorDir(Shape b, Point dir)
	{
		dir = dir.normalize();
		Global.collisionCalls++;
		float mag = 0f;
		float maxMag = 0f;
		foreach (Point point2 in points)
		{
			Line line2 = new Line(point2, point2.add(dir.times(10000f)));
			foreach (Line line3 in b.getLines())
			{
				Point? intersectPoint2 = line3.getIntersectPoint(line2);
				if (intersectPoint2.HasValue)
				{
					mag = point2.distanceTo(intersectPoint2.Value);
					if (mag > maxMag)
					{
						maxMag = mag;
					}
				}
			}
		}
		foreach (Point point in b.points)
		{
			Line line = new Line(point, point.add(dir.times(-10000f)));
			foreach (Line line4 in getLines())
			{
				Point? intersectPoint = line4.getIntersectPoint(line);
				if (intersectPoint.HasValue)
				{
					mag = point.distanceTo(intersectPoint.Value);
					if (mag > maxMag)
					{
						maxMag = mag;
					}
				}
			}
		}
		if (maxMag == 0f)
		{
			return null;
		}
		return dir.times(maxMag);
	}

	public Point? getSnapVector(Shape b, Point dir)
	{
		float mag = 0f;
		float minMag = float.MaxValue;
		foreach (Point point in points)
		{
			Line line = new Line(point, point.add(dir.times(10000f)));
			foreach (Line line2 in b.getLines())
			{
				Point? intersectPoint = line2.getIntersectPoint(line);
				if (intersectPoint.HasValue)
				{
					mag = point.distanceTo(intersectPoint.Value);
					if (mag < minMag)
					{
						minMag = mag;
					}
				}
			}
		}
		if (mag == 0f)
		{
			return null;
		}
		return dir.times(minMag);
	}

	public Shape clone(float x, float y)
	{
		List<Point> points = new List<Point>();
		for (int i = 0; i < this.points.Count; i++)
		{
			Point point = this.points[i];
			points.Add(new Point(point.x + x, point.y + y));
		}
		return new Shape(points, normals);
	}
}
