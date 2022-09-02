using System.Collections.Generic;

namespace MMXOnline;

public class DieEffectParticles
{
	public Point centerPos;

	public float time;

	public float ang;

	public float alpha = 1f;

	public List<Actor> dieParts = new List<Actor>();

	public bool destroyed;

	public DieEffectParticles(Point centerPos, int charNum)
	{
		this.centerPos = centerPos;
		for (float i = ang; i < ang + 360f; i += 22.5f)
		{
			_ = this.centerPos;
			Helpers.cosd(i);
			_ = time;
			_ = this.centerPos;
			Helpers.sind(i);
			_ = time;
			DieParticleActor diePart = new DieParticleActor((charNum == 1) ? "die_particle_zero" : "die_particle", new Point(centerPos.x, centerPos.y));
			dieParts.Add(diePart);
		}
	}

	public void render(float offsetX, float offsetY)
	{
		int counter = 0;
		for (float i = ang; i < ang + 360f; i += 22.5f)
		{
			if (counter >= dieParts.Count)
			{
				continue;
			}
			Actor diePart = dieParts[counter];
			if (diePart != null)
			{
				float x = centerPos.x + Helpers.cosd(i) * time * 150f;
				float y = centerPos.y + Helpers.sind(i) * time * 150f;
				float halfWidth = 10f;
				Rect rect = new Rect(x - halfWidth, y - halfWidth, x + halfWidth, y + halfWidth);
				Rect camRect = new Rect(Global.level.camX, Global.level.camY, Global.level.camX + (float)Global.viewScreenW, Global.level.camY + (float)Global.viewScreenH);
				if (rect.overlaps(camRect))
				{
					int frameIndex = MathF.Round(time * 20f) % diePart.sprite.frames.Count;
					diePart.sprite.draw(frameIndex, x + offsetX, y + offsetY, 1, 1, null, alpha, 1f, 1f, 2000000L);
				}
				counter++;
			}
		}
	}

	public void update()
	{
		time += Global.spf;
		alpha = Helpers.clamp01(1f - time * 0.5f);
		ang += Global.spf * 100f;
		if (alpha <= 0f)
		{
			destroy();
		}
	}

	public void destroy()
	{
		foreach (Actor diePart in dieParts)
		{
			diePart.destroySelf();
		}
		destroyed = true;
	}
}
