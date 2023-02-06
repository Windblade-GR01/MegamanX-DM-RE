using System.Collections.Generic;

namespace MMXOnline;

public class TurnZone : Geometry
{
	public int xDir;

	public bool jumpAfterTurn;

	public TurnZone(string name, List<Point> points, int xDir, bool jumpAfterTurn)
		: base(name, points)
	{
		base.collider.isTrigger = true;
		this.xDir = xDir;
		this.jumpAfterTurn = jumpAfterTurn;
	}
}
