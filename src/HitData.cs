using System.Collections.Generic;

namespace MMXOnline;

public class HitData
{
	public Point? normal;

	public List<Point> hitPoints;

	public List<Line> hitLines;

	public Point? hitPoint
	{
		get
		{
			if (hitPoints.Count == 0)
			{
				return null;
			}
			if (hitPoints.Count == 1)
			{
				return hitPoints[0];
			}
			return Point.average(hitPoints);
		}
	}

	public List<Line> distinctHitLines
	{
		get
		{
			List<Line> retLines = new List<Line>();
			for (int i = 0; i < hitLines.Count; i++)
			{
				bool dontAdd = false;
				for (int j = i - 1; j >= 0; j--)
				{
					if (hitLines[i].equals(hitLines[j]))
					{
						dontAdd = true;
						break;
					}
				}
				if (!dontAdd)
				{
					retLines.Add(hitLines[i]);
				}
			}
			return retLines;
		}
	}

	public HitData(Point? normal, List<Point> hitPoints, List<Line> hitLines = null)
	{
		this.normal = normal;
		this.hitPoints = hitPoints ?? new List<Point>();
		this.hitLines = hitLines ?? new List<Line>();
	}
}
