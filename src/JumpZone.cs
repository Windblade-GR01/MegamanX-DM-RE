using System.Collections.Generic;

namespace MMXOnline;

public class JumpZone : Geometry
{
	public string targetNode;

	public int forceDir;

	public float jumpTime;

	public JumpZone(string name, List<Point> points, string targetNode, int forceDir, float jumpTime)
		: base(name, points)
	{
		base.collider.isTrigger = true;
		this.targetNode = targetNode;
		this.forceDir = forceDir;
		this.jumpTime = jumpTime;
	}
}
