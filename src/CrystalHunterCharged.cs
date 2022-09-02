using SFML.Graphics;

namespace MMXOnline;

public class CrystalHunterCharged : Actor
{
	public float time;

	public Player owner;

	public Shader timeSlowShader;

	public const int radius = 120;

	public CrystalHunterCharged(Point pos, Player owner, ushort? netId, bool ownedByLocalPlayer)
		: base("empty", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		useGravity = false;
		this.owner = owner;
		try
		{
			if (Options.main.enablePostProcessing)
			{
				timeSlowShader = Helpers.cloneShader("timeslow");
			}
		}
		catch
		{
		}
		Global.level.chargedCrystalHunters.Add(this);
	}

	public override void update()
	{
		base.update();
		Point screenCoords = new Point(pos.x - Global.level.camX, pos.y - Global.level.camY);
		Point normalizedCoords = new Point(screenCoords.x / (float)Global.viewScreenW, 1f - screenCoords.y / (float)Global.viewScreenH);
		if (timeSlowShader != null)
		{
			timeSlowShader.SetUniform("x", normalizedCoords.x);
			timeSlowShader.SetUniform("y", normalizedCoords.y);
			timeSlowShader.SetUniform("t", Global.time);
			if (Global.viewSize == 2)
			{
				timeSlowShader.SetUniform("r", 0.25f);
			}
			else
			{
				timeSlowShader.SetUniform("r", 0.5f);
			}
		}
		time += Global.spf;
		if (time > 4f)
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		Global.level.chargedCrystalHunters.Remove(this);
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (timeSlowShader == null && Global.frameCount % 24 < 12)
		{
			DrawWrappers.DrawCircle(pos.x, pos.y, 120f, filled: true, new Color(0, 0, 0, 64), 0f, -2000001L);
		}
	}
}
