using SFML.Graphics;

namespace MMXOnline;

public class CrystalHunterCharged : Actor
{
	public float time;

	public Player owner;

	public Shader timeSlowShader;

	public const int radius = 120;

	public float drawRadius = 120f;

	public float drawAlpha = 64f;

	public bool isSnails;

	private float maxTime = 4f;

	private float soundTime;

	public CrystalHunterCharged(Point pos, Player owner, ushort? netId, bool ownedByLocalPlayer, float? overrideTime = null, bool sendRpc = false)
		: base("empty", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		useGravity = false;
		this.owner = owner;
		isSnails = overrideTime.HasValue;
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
		if (isSnails)
		{
			maxTime = overrideTime.Value;
			netOwner = owner;
			netActorCreateId = NetActorCreateId.CrystalHunterCharged;
			if (sendRpc)
			{
				createActorRpc(owner.id);
			}
		}
	}

	public override void update()
	{
		base.update();
		Point screenCoords = new Point(pos.x - Global.level.camX, pos.y - Global.level.camY);
		Point normalizedCoords = new Point(screenCoords.x / (float)Global.viewScreenW, 1f - screenCoords.y / (float)Global.viewScreenH);
		if (isSnails)
		{
			Helpers.decrementTime(ref soundTime);
			if (soundTime == 0f)
			{
				playSound("csnailSlowLoop");
				soundTime = 1.09f;
			}
		}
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
		if (timeSlowShader == null)
		{
			drawRadius = 120f + 0.5f * MathF.Sin(Global.time * 10f);
			drawAlpha = 64f + 32f * MathF.Sin(Global.time * 10f);
		}
		if (ownedByLocalPlayer)
		{
			time += Global.spf;
			if (time > maxTime)
			{
				destroySelf();
			}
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
		if (timeSlowShader != null)
		{
			return;
		}
		Color fillColor = new Color(96, 80, 240, Helpers.toByte(drawAlpha));
		Color lineColor = new Color(208, 200, 240, Helpers.toByte(drawAlpha));
		if (owner.alliance == 1)
		{
			Level level = Global.level;
			if (level != null && level.gameMode?.isTeamMode == true)
			{
				fillColor = new Color(240, 80, 96, Helpers.toByte(drawAlpha));
			}
		}
		float x2 = pos.x;
		float y2 = pos.y;
		float num = drawRadius;
		Color color = fillColor;
		long depth = -2000001L;
		uint? pointCount = 50u;
		DrawWrappers.DrawCircle(x2, y2, num, filled: true, color, 0f, depth, isWorldPos: true, null, pointCount);
		float randY = Helpers.randomRange(-1f, 1f);
		float xLen = MathF.Sqrt(1f - MathF.Pow(randY, 2)) * drawRadius;
		float randThickness = Helpers.randomRange(0.5f, 2f);
		DrawWrappers.DrawLine(pos.x - xLen, pos.y + randY * drawRadius, pos.x + xLen, pos.y + randY * drawRadius, lineColor, randThickness, -2000001L);
	}
}
