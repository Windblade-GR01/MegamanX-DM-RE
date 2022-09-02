using SFML.Graphics;

namespace MMXOnline;

public class AssassinBulletTrailAnim : Anim
{
	private Point sPos;

	private Actor proj;

	private Point lastProjPos;

	private float fadeTime;

	private const float maxFadeTime = 0.5f;

	public AssassinBulletTrailAnim(Point pos, Actor proj, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, "empty", 1, netId, destroyOnEnd: false, sendRpc, ownedByLocalPlayer)
	{
		this.proj = proj;
		sPos = pos;
		lastProjPos = proj.pos;
	}

	public override void update()
	{
		base.update();
		if (proj != null)
		{
			lastProjPos = proj.pos;
		}
		fadeTime += Global.spf;
		if (fadeTime > 0.5f)
		{
			destroySelf();
		}
	}

	public override void render(float x, float y)
	{
		byte alpha = (byte)(255f * (0.5f - fadeTime));
		DrawWrappers.DrawLine(sPos.x, sPos.y, lastProjPos.x, lastProjPos.y, new Color(128, 128, 128, alpha), 4f, zIndex - 100);
		DrawWrappers.DrawLine(sPos.x, sPos.y, lastProjPos.x, lastProjPos.y, new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, alpha), 2f, zIndex - 100);
	}
}
