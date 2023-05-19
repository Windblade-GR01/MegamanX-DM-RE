using System.Collections.Generic;

namespace MMXOnline;

public class BusterX3Proj2 : Projectile
{
	public int type;

	public List<Point> lastPositions = new List<Point>();

	public BusterX3Proj2(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 2f, player, (type == 0 || type == 3) ? "buster4_x3_orbit" : "buster4_x3_orbit2", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster4_fade";
		this.type = type;
		reflectable = true;
		nonReflectableByFlameBurner = true;
		forceDeflect = true;
		maxTime = 0.675f;
		fadeOnAutoDestroy = true;
		projId = 5;
		if (type == 0)
		{
			vel = new Point(-200 * xDir, -100f);
		}
		if (type == 1)
		{
			vel = new Point(-150 * xDir, -50f);
		}
		if (type == 2)
		{
			vel = new Point(-150 * xDir, 50f);
		}
		if (type == 3)
		{
			vel = new Point(-200 * xDir, 100f);
		}
		base.frameSpeed = 0f;
		base.frameIndex = 0;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, (byte)type);
		}
	}

	public override void update()
	{
		base.update();
		float maxSpeed = 600f;
		vel.inc(new Point(Global.spf * 1500f * (float)xDir, 0f));
		if (MathF.Abs(vel.x) > maxSpeed)
		{
			vel.x = maxSpeed * (float)xDir;
		}
		lastPositions.Add(pos);
		if (lastPositions.Count > 4)
		{
			lastPositions.RemoveAt(0);
		}
	}

	public override void render(float x, float y)
	{
		string spriteName = ((type == 0 || type == 3) ? "buster4_x3_orbit" : "buster4_x3_orbit2");
		if (lastPositions.Count > 2)
		{
			Global.sprites[spriteName].draw(2, lastPositions[2].x + x, lastPositions[2].y + y, 1, 1, null, 1f, 1f, 1f, zIndex);
		}
		if (lastPositions.Count > 1)
		{
			Global.sprites[spriteName].draw(3, lastPositions[1].x + x, lastPositions[1].y + y, 1, 1, null, 1f, 1f, 1f, zIndex);
		}
		base.render(x, y);
	}
}
