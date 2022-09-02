using SFML.Graphics;

namespace MMXOnline;

public class RekkohaEffect : Effect
{
	public RekkohaEffect()
		: base(new Point(Global.level.camX, Global.level.camY))
	{
	}

	public override void update()
	{
		base.update();
		pos.x = Global.level.camX;
		pos.y = Global.level.camY;
		if (effectTime > 2f)
		{
			destroySelf();
		}
	}

	public override void render(float offsetX, float offsetY)
	{
		if (Global.level.server.fixedCamera)
		{
			return;
		}
		offsetX += pos.x;
		offsetY += pos.y;
		if (effectTime < 0.15f)
		{
			byte alpha = (byte)(255f * (effectTime * 4f));
			DrawWrappers.DrawRect(offsetX, offsetY, offsetX + 298f, offsetY + 224f, filled: true, new Color(0, 0, 0, alpha), 0f, -3000000L);
			return;
		}
		if (effectTime < 0.2f)
		{
			DrawWrappers.DrawRect(offsetX, offsetY, offsetX + 298f, offsetY + 224f, filled: true, new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue), 0f, -3000000L);
			return;
		}
		for (int i = 0; i < 38; i++)
		{
			float offY;
			for (offY = effectTime * 448f * (float)((i % 2 == 0) ? 1 : (-1)); offY > 596f; offY -= 596f)
			{
			}
			for (; offY < -596f; offY += 596f)
			{
			}
			int index = i + (int)(effectTime * 20f);
			Global.sprites["rekkoha_effect_strip"].draw(index % 3, offsetX + (float)(i * 8), offsetY + offY - 596f, 1, 1, null, 1f, 1f, 1f, -2999990L);
			Global.sprites["rekkoha_effect_strip"].draw(index % 3, offsetX + (float)(i * 8), offsetY + offY, 1, 1, null, 1f, 1f, 1f, -2999990L);
			Global.sprites["rekkoha_effect_strip"].draw(index % 3, offsetX + (float)(i * 8), offsetY + offY + 596f, 1, 1, null, 1f, 1f, 1f, -2999990L);
		}
	}
}
