using System.Collections.Generic;

namespace MMXOnline;

public class BackwallZone : Geometry
{
	public bool isExclusion;

	public BackwallZone(string name, List<Point> points, bool isExclusion)
		: base(name, points)
	{
		base.collider.isTrigger = true;
		this.isExclusion = isExclusion;
	}
}
