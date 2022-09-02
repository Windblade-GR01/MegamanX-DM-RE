namespace MMXOnline;

public class UpdraftParticle
{
	public Point pos;

	public float time;

	public const float maxTime = 0.25f;

	public UpdraftParticle(Point pos, float time)
	{
		this.pos = pos;
		this.time = time;
	}
}
