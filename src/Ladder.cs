using System.Collections.Generic;

namespace MMXOnline;

public class Ladder : Geometry
{
	public Ladder(string name, List<Point> points)
		: base(name, points)
	{
		base.collider.isTrigger = true;
	}
}
