using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class Gate : Wall
{
	public Gate(string name, List<Point> points)
		: base(name, points)
	{
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Rect rect = base.collider.shape.getRect();
		float x2 = rect.x1;
		float x3 = rect.x2;
		float y2 = rect.y1;
		float y3 = rect.y2;
		float xMod = (x3 - x2) % 5f;
		if (xMod != 0f)
		{
			x3 += 5f - xMod;
		}
		float yMod = (y3 - y2) % 5f;
		if (yMod != 0f)
		{
			y3 += 5f - yMod;
		}
		for (float i = x2; i <= x3; i += 5f)
		{
			DrawWrappers.DrawLine(i, y2, i, y3, new Color(128, 128, 128), 1f, -3000000L);
		}
		for (float j = y2; j <= y3; j += 5f)
		{
			if (!(j < 0f) && !(j > (float)Global.level.height))
			{
				DrawWrappers.DrawLine(x2, j, x3, j, new Color(128, 128, 128), 1f, -3000000L);
			}
		}
	}
}
