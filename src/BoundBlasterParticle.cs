using SFML.Graphics;

namespace MMXOnline;

public class BoundBlasterParticle : Anim
{
	private bool isRed;

	private const float radius = 10f;

	public BoundBlasterParticle(Point pos, bool isRed)
		: base(pos, "empty", 1, null, destroyOnEnd: false)
	{
		ttl = 0.25f;
		this.isRed = isRed;
	}

	public override void update()
	{
		base.update();
	}

	public override void render(float x, float y)
	{
		float radiusProgress = 1f - time / (ttl.Value * 4f);
		float alphaProgress = 1f - time / ttl.Value;
		Color col = new Color(167, 195, byte.MaxValue, (byte)(alphaProgress * 255f));
		Color col2 = new Color(74, 78, 221, (byte)(alphaProgress * 255f));
		if (isRed)
		{
			col = new Color(byte.MaxValue, 195, 167, (byte)(alphaProgress * 255f));
			col2 = new Color(221, 78, 74, (byte)(alphaProgress * 255f));
		}
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, 10f * radiusProgress, filled: false, col, 1f, zIndex, isWorldPos: true, col);
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, 11f * radiusProgress, filled: false, col2, 1f, zIndex, isWorldPos: true, col2);
	}
}
