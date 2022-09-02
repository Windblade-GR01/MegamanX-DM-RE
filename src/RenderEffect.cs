namespace MMXOnline;

public class RenderEffect
{
	public RenderEffectType type;

	public float time;

	public float flashTime;

	public RenderEffect(RenderEffectType type, float flashTime = 0f, float time = float.MaxValue)
	{
		this.type = type;
		this.flashTime = flashTime;
		this.time = time;
	}

	public bool isFlashing()
	{
		return time < flashTime;
	}
}
