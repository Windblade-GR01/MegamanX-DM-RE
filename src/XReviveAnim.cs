using SFML.Graphics;

namespace MMXOnline;

public class XReviveAnim : Anim
{
	public float startRadius = 150f;

	public XReviveAnim(Point pos, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, "empty", 1, netId, destroyOnEnd: false, sendRpc, ownedByLocalPlayer)
	{
		ttl = 1f;
	}

	public override void update()
	{
		base.update();
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, startRadius * (1f - time / ttl.Value), filled: false, Color.White, 5f, zIndex + 1, isWorldPos: true, Color.White);
	}
}
