namespace MMXOnline;

public class Effect
{
	public Point pos;

	public float effectTime;

	public Effect(Point pos)
	{
		this.pos = pos;
		Global.level.addEffect(this);
	}

	public virtual void update()
	{
		effectTime += Global.spf;
	}

	public virtual void render(float offsetX, float offsetY)
	{
	}

	public virtual void destroySelf()
	{
		Global.level.effects.Remove(this);
	}
}
