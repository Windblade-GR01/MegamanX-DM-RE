using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class BBuffaloBeamProj : Projectile
{
	public Point startPos;

	public BlizzardBuffalo bb;

	public bool released;

	public float moveDistance2;

	public float maxDistance2;

	public BBuffaloBeamProj(Weapon weapon, Point pos, int xDir, BlizzardBuffalo bb, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 150f, 0f, player, "bbuffalo_proj_beam_head", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 338;
		setStartPos(pos.addxy(-xDir * 10, 0f));
		maxDistance2 = 200f;
		this.bb = bb;
		setIndestructableProperties();
		if (sendRpc)
		{
			byte[] bbNetIdBytes = BitConverter.GetBytes(bb.netId.GetValueOrDefault());
			rpcCreate(pos, player, netProjId, xDir, bbNetIdBytes[0], bbNetIdBytes[1]);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer || bb == null)
		{
			return;
		}
		moveDistance2 += speed * Global.spf;
		if (!released)
		{
			setStartPos(startPos.add(new Point(bb.deltaPos.x, 0)));
			pos.y = bb.pos.y - 28;
			startPos.y = bb.pos.y - 28;
			if (moveDistance2 > maxDistance2)
			{
				release();
			}
		}
		else
		{
			setStartPos(startPos.addxy((float)xDir * speed * Global.spf, 0f));
			if (moveDistance2 > maxDistance2)
			{
				destroySelf();
			}
		}
	}

	public void release()
	{
		if (!released)
		{
			released = true;
			vel = Point.zero;
			maxDistance2 = moveDistance2;
			moveDistance2 = 0f;
		}
	}

	/*public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			release();
		}
	}*/

	public void setStartPos(Point startPos)
	{
		this.startPos = startPos;
		base.globalCollider = new Collider(getPoints(), isTrigger: true, null, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
	}

	public List<Point> getPoints()
	{
		List<Point> points = new List<Point>();
		if (xDir == 1)
		{
			points.Add(new Point(startPos.x, startPos.y - 24f));
			points.Add(new Point(pos.x, pos.y - 24f));
			points.Add(new Point(pos.x, pos.y + 24f));
			points.Add(new Point(startPos.x, startPos.y + 24f));
		}
		else
		{
			points.Add(new Point(pos.x, pos.y - 24f));
			points.Add(new Point(startPos.x, startPos.y - 24f));
			points.Add(new Point(startPos.x, startPos.y + 24f));
			points.Add(new Point(pos.x, pos.y + 24f));
		}
		return points;
	}

	public override void render(float x, float y)
	{
		if (base.globalCollider?.shape.points != null)
		{
			DrawWrappers.DrawPolygon(color: new Color(184, 248, 248), points: getPoints(), fill: true, depth: bb?.zIndex ?? zIndex);
			base.render(x, y);
			Global.sprites["bbuffalo_proj_beam_head"].draw(0, startPos.x, startPos.y, -xDir, 1, null, 1f, 1f, 1f, zIndex);
		}
	}
}
