using System.Collections.Generic;

namespace MMXOnline;

public class RaycastHitData
{
	public List<IDamagable> hitGos = new List<IDamagable>();

	public Point hitPos;

	public bool isHeadshot;
}
