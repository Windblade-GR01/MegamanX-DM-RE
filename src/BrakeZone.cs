using System.Collections.Generic;

namespace MMXOnline;

public class BrakeZone : Geometry
{
	public BrakeZone(string name, List<Point> points)
		: base(name, points)
	{
		base.collider.isTrigger = true;
	}
}
