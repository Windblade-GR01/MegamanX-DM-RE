namespace MMXOnline;

public class ParasiteAnim : Anim
{
	private float flashFrameTime;

	private float flashFramePeriod = 0.25f;

	private int flashFrameIndex;

	public ParasiteAnim(Point pos, string spriteName, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, spriteName, 1, netId, destroyOnEnd: false, sendRpc, ownedByLocalPlayer)
	{
	}

	public override void update()
	{
		base.update();
		flashFrameTime += Global.spf;
		if (flashFrameTime > flashFramePeriod)
		{
			flashFrameTime = 0f;
			flashFrameIndex++;
			if (flashFrameIndex > 3)
			{
				flashFrameIndex = 0;
			}
		}
		flashFramePeriod -= Global.spf * 0.125f;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Global.sprites["parasitebomb_light2"].draw(flashFrameIndex, pos.x + x, pos.y + y, 1, 1, null, 1f, 1f, 1f, zIndex);
	}
}
