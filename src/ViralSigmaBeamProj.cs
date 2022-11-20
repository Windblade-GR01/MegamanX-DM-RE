using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class ViralSigmaBeamProj : Projectile
{
	private float soundTime;

	public float bottomY;

	private float explosionTime;

	public ViralSigmaBeamProj(Weapon weapon, Point pos, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 1f, player, "empty", 26, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 264;
		destroyOnHit = false;
		reflectable = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		bottomY = pos.y;
		getBottomY();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void getBottomY()
	{
		if (ownedByLocalPlayer)
		{
			float beamLength = ((base.owner?.character == null) ? 150f : (base.owner.character.viralSigmaBeamLength * 150f));
			bottomY = Global.level.raycast(pos.addxy(0f, -10f), pos.addxy(0f, beamLength), new List<Type> { typeof(Wall) })?.hitData?.hitPoint?.y ?? (pos.y + beamLength);
		}
		if (globalCollider == null)
		{
			List<Point> points = new List<Point>
			{
				default(Point),
				default(Point),
				default(Point),
				default(Point)
			};
			globalCollider = new Collider(points, isTrigger: true, null, isClimbable: false, isStatic: false, 0, new Point(0f, 0f));
		}
		globalCollider._shape.points[0] = pos.addxy(-9f, 0f);
		globalCollider._shape.points[1] = pos.addxy(8f, 0f);
		globalCollider._shape.points[2] = pos.addxy(8f, bottomY - pos.y);
		globalCollider._shape.points[3] = pos.addxy(-9f, bottomY - pos.y);
	}

	public override void update()
	{
		base.update();
		getBottomY();
		Helpers.decrementTime(ref soundTime);
		Helpers.decrementTime(ref explosionTime);
		if (soundTime == 0f)
		{
			playSound("viralSigmaBeam");
			soundTime = 0.164f;
		}
		if (explosionTime == 0f)
		{
			playSound("explosion");
			new Anim(new Point(pos.x, bottomY).addRand(10, 10), "explosion", 1, null, destroyOnEnd: true);
			explosionTime = 0.15f;
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		int r = 200 + (int)(MathF.Sin(Global.time * 25f) * 55f);
		DrawWrappers.DrawRect(color: new Color((byte)r, 0, 0, 128), x1: pos.x - 9f, y1: pos.y, x2: pos.x + 8f, y2: bottomY, filled: true, thickness: 1f, depth: -2000000L);
	}
}
