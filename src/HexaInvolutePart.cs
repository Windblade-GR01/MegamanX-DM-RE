namespace MMXOnline;

public class HexaInvolutePart
{
	public float time;

	public Point pos;

	public float angle;

	public float baseRadius;

	public float maxTime = 0.15f;

	public HexaInvolutePart(Point pos)
	{
		time = 0f;
		angle = Helpers.randomRange(0, 360);
		Point randInc = Point.createFromAngle(angle).times(Helpers.randomRange(0, 10));
		this.pos = pos.add(randInc);
		baseRadius = Helpers.randomRange(0.1f, 0.5f);
	}

	public float getAlpha()
	{
		return 1f - 0.5f * (time / maxTime);
	}

	public float getRadius()
	{
		float timeProcess = time / maxTime;
		return baseRadius * (1f + timeProcess);
	}

	public Point getPos()
	{
		float x = pos.x + Helpers.cosd(angle) * time * 50f;
		float partY = pos.y + Helpers.sind(angle) * time * 50f;
		return new Point(x, partY);
	}
}
