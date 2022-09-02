namespace MMXOnline;

public struct IntersectData
{
	public Point intersectPoint;

	public Point normal;

	public IntersectData(Point intersectPoint, Point normal)
	{
		this.intersectPoint = intersectPoint;
		this.normal = normal;
	}
}
