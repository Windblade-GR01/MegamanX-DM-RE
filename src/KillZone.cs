using System.Collections.Generic;

namespace MMXOnline;

public class KillZone : Geometry
{
	public bool killInvuln;

	public KillZone(string name, List<Point> points, bool killInvuln)
		: base(name, points)
	{
		this.killInvuln = killInvuln;
		base.collider.isTrigger = true;
	}
}
