using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class MorphMBeamProj : Projectile
{
	public Point endPos;

	public Point defaultEndPos;
	public Point lastPos;

	public Maverick ownerMaverick;

	public MorphMBeamProj(
		Weapon weapon, Maverick ownerMaverick, Point pos, Point endPos, int xDir,
		Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 0f, 4f, player, "morphm_beam",
		26, 0.5f, netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)ProjIds.MorphMBeam;
		maxTime = 0.33f;
		defaultEndPos = endPos - pos;
		setIndestructableProperties();
		CollideData hit = Global.level.raycastAllSorted(pos, endPos, new List<Type> { typeof(Wall) }).FirstOrDefault();
		if (hit != null)
		{
			endPos = hit.getHitPointSafe();
		}
		setEndPos(endPos);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		if (ownedByLocalPlayer) {
			this.ownerMaverick = ownerMaverick;
		}
	}

	public override void update() {
		base.update();
		if (lastPos.x != pos.x || lastPos.y != pos.y) {
			endPos = defaultEndPos + pos;
			CollideData hit = Global.level.raycastAllSorted(pos, endPos, new List<Type> { typeof(Wall) }).FirstOrDefault();
			if (hit != null) {
				endPos = hit.getHitPointSafe();
			}
			setEndPos(endPos);
		}
		lastPos = pos;

		if (ownedByLocalPlayer && ownerMaverick != null) {
			pos = ownerMaverick.pos.addxy(8 * ownerMaverick.xDir, -27);
		}
	}

	public void setEndPos(Point endPos)
	{
		this.endPos = endPos;
		float ang = pos.directionToNorm(endPos).angle;
		List<Point> points = new List<Point>();
		if (xDir == 1)
		{
			float sideY2 = 8f * Helpers.cosd(ang);
			float sideX2 = -8f * Helpers.sind(ang);
			points.Add(new Point(pos.x - sideX2, pos.y - sideY2));
			points.Add(new Point(endPos.x - sideX2, endPos.y - sideY2));
			points.Add(new Point(endPos.x + sideX2, endPos.y + sideY2));
			points.Add(new Point(pos.x + sideX2, pos.y + sideY2));
		}
		else
		{
			float sideY = 8f * Helpers.cosd(ang);
			float sideX = 8f * Helpers.sind(ang);
			points.Add(new Point(endPos.x - sideX, endPos.y + sideY));
			points.Add(new Point(endPos.x + sideX, endPos.y - sideY));
			points.Add(new Point(pos.x + sideX, pos.y - sideY));
			points.Add(new Point(pos.x - sideX, pos.y + sideY));
		}
		base.globalCollider = new Collider(points, isTrigger: true, null, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
	}

	public override void render(float x, float y)
	{
		List<Color> colors = new List<Color>
		{
			new Color(49, byte.MaxValue, byte.MaxValue, 192),
			new Color(66, 40, byte.MaxValue, 192),
			new Color(49, byte.MaxValue, 33, 192),
			new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, 192),
			new Color(byte.MaxValue, 40, 33, 192),
			new Color(byte.MaxValue, 40, byte.MaxValue, 192),
			new Color(byte.MaxValue, byte.MaxValue, 33, 192)
		};
		if (MathF.Abs(pos.y - endPos.y) < 0.1f)
		{
			DrawWrappers.DrawLine(pos.x, pos.y, endPos.x, endPos.y, colors[base.frameIndex], 16f, -500000L);
			return;
		}
		DrawWrappers.DrawPolygon(new List<Point>
		{
			pos.addxy(-8f, 0f),
			endPos.addxy(-8f, 0f),
			endPos.addxy(8f, 0f),
			pos.addxy(8f, 0f)
		}, colors[base.frameIndex], fill: true, 2000000L);
	}
}
