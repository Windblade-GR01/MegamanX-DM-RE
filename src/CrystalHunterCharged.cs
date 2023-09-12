using SFML.Graphics;

namespace MMXOnline;

public class CrystalHunterCharged : Actor
{
	public float time;

	public Player owner;

	public ShaderWrapper timeSlowShader;

	public const int radius = 120;

	public float drawRadius = 10;

	public float drawAlpha = 64f;

	public bool isSnails;

	private float maxTime = 6;

	private float soundTime;

	private Actor internalFollowActor = null;

	public Actor followActor {
		set { internalFollowActor = value; }
		get {
			if (internalFollowActor?.destroyed == true) {
				internalFollowActor = null;
			}
			return internalFollowActor;
		}
	}

	public CrystalHunterCharged(Point pos, Player owner, ushort? netId, bool ownedByLocalPlayer, float? overrideTime = null, bool sendRpc = false)
		: base("empty", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		useGravity = false;
		this.owner = owner;
		isSnails = overrideTime.HasValue;
		if (Options.main.enablePostProcessing)
		{
			timeSlowShader = Helpers.cloneShaderSafe("timeslow");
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
		if (maxTime - time <= 1) {
			drawRadius = (120f) * (maxTime - time);
			if (drawRadius <= 2) {
				drawRadius = 2;
			}
		}
		else if (drawRadius < 120) {
			drawRadius += 120f * Global.spf;
			if (drawRadius >= 120) {
				drawRadius = 120;
			}
		}
		

		Point screenCoords = new Point(pos.x - Global.level.camX, pos.y - Global.level.camY);
		Point normalizedCoords = new Point(screenCoords.x / (float)Global.viewScreenW, 1f - screenCoords.y / (float)Global.viewScreenH);
			Helpers.decrementTime(ref soundTime);
			if (soundTime == 0f)
			{
				playSound("csnailSlowLoop");
				soundTime = 1.3f;
			}
		if (timeSlowShader != null)
		{
			timeSlowShader.SetUniform("x", normalizedCoords.x);
			timeSlowShader.SetUniform("y", normalizedCoords.y);
			timeSlowShader.SetUniform("t", Global.time);
			if (Global.viewSize == 2)
			{
				timeSlowShader.SetUniform("r", 0.25f * (drawRadius / 120f));
			}
			else
			{
				timeSlowShader.SetUniform("r", 0.5f * (drawRadius / 120f));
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
			if (followActor != null) {
				pos = followActor.pos;
			}
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		Global.level.chargedCrystalHunters.Remove(this);
	}

	public override void render(float x, float y) {
		base.render(x, y);

		Color fillColor = new Color(96, 80, 240, 48);
		Color lineColor = new Color(208, 200, 240, 128);
		if (owner.alliance == 1) {
			Level level = Global.level;
			if (level != null && level.gameMode?.isTeamMode == true) {
				fillColor = new Color(240, 80, 96, 48);
			}
		}
		float lineRadius = drawRadius - 8;
		Color color = fillColor;
		long depth = ZIndex.Backwall + 10;
		uint? pointCount = 25;
		DrawWrappers.DrawCircle(
			 pos.x + x, pos.y + y, lineRadius, filled: true, color, 0f, depth, isWorldPos: true, null, pointCount
		);
		float randY = Helpers.randomRange(-1f, 1f);
		float xLen = MathF.Sqrt(1f - MathF.Pow(randY, 2)) * lineRadius;
		float randThickness = Helpers.randomRange(0.5f, 2f);
		DrawWrappers.DrawLine(
			pos.x - xLen, pos.y + randY * lineRadius, pos.x + xLen, pos.y + randY * lineRadius,
			lineColor, randThickness, -2000001L
		);
	}
}
