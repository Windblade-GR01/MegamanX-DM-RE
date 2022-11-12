using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class TriadThunderProjCharged : Projectile
{
	private GameObject currentWall;

	private List<Point> dests;

	private int? destIndex;

	private float crawlSpeed = 250f;

	private float initWallCooldown;

	public TriadThunderProjCharged(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, "triadthunder_charged", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 57;
		if (type == 1)
		{
			maxTime = 1f;
			projId = 229;
			changeSprite("sparkm_proj_spark", resetFrame: true);
		}
		else
		{
			maxTime = 1.5f;
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (ownedByLocalPlayer)
		{
			List<CollideData> wallCollideDatas = Global.level.getTriggerList(this, 0f, 0f, null, typeof(Wall));
			if (wallCollideDatas.Count == 0)
			{
				initWall(null, null, useCooldown: false);
			}
			else
			{
				Tuple<Line, CollideData> bestWallCollideData = getAllowedWallCollideDatas(wallCollideDatas).OrderBy(delegate(Tuple<Line, CollideData> cd)
				{
					Line item = cd.Item1;
					return MathF.Abs(item.y2 - item.y1) / Helpers.clampMin(MathF.Abs(item.x2 - item.x1), 1f);
				}).FirstOrDefault();
				if (bestWallCollideData != null)
				{
					initWall(bestWallCollideData.Item2, bestWallCollideData.Item1, useCooldown: false);
				}
				else
				{
					initWall(null, null, useCooldown: false);
				}
			}
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	private List<Tuple<Line, CollideData>> getAllowedWallCollideDatas(List<CollideData> wallCollideDatas)
	{
		List<Tuple<Line, CollideData>> results = new List<Tuple<Line, CollideData>>();
		_ = Global.breakpoint;
		foreach (CollideData wallCollideData in wallCollideDatas)
		{
			foreach (Line line in wallCollideData.hitData.distinctHitLines)
			{
				results.Add(new Tuple<Line, CollideData>(line, wallCollideData));
			}
		}
		foreach (Tuple<Line, CollideData> item in results)
		{
			_ = item;
		}
		return results;
	}

	public void initWall(CollideData wallCollideData, Line? line, bool useCooldown)
	{
		if (useCooldown)
		{
			if (initWallCooldown > 0f)
			{
				return;
			}
			initWallCooldown = 0.1f;
		}
		destIndex = null;
		if (wallCollideData != null && line.HasValue)
		{
			currentWall = wallCollideData.gameObject;
			dests = currentWall.collider.shape.points;
			Point firstPoint = ((xDir == -1) ? line.Value.point1 : line.Value.point2);
			for (int i = 0; i < dests.Count; i++)
			{
				if (dests[i].equals(firstPoint))
				{
					destIndex = i;
					break;
				}
			}
		}
		if (!destIndex.HasValue)
		{
			vel = new Point((float)xDir * crawlSpeed, 0f);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Helpers.decrementTime(ref initWallCooldown);
		if (!destIndex.HasValue)
		{
			return;
		}
		Point destPoint = dests[destIndex.Value];
		Point dirToDest = pos.directionToNorm(destPoint);
		move(dirToDest.times(crawlSpeed));
		if (pos.distanceTo(destPoint) < 5f)
		{
			destIndex += xDir;
			if (destIndex >= dests.Count)
			{
				destIndex = 0;
			}
			else if (destIndex < 0)
			{
				destIndex = dests.Count - 1;
			}
		}
		Point origin = pos;
		List<CollideData> collideDatas = Global.level.raycastAll(origin, origin.add(dirToDest.times(12f)), new List<Type> { typeof(Wall) });
		Point origin2 = origin.add(dirToDest.leftNormal().times(12f));
		collideDatas.AddRange(Global.level.raycastAll(origin2, origin2.add(dirToDest.times(12f)), new List<Type> { typeof(Wall) }));
		Point origin3 = origin.add(dirToDest.rightNormal().times(12f));
		collideDatas.AddRange(Global.level.raycastAll(origin3, origin3.add(dirToDest.times(12f)), new List<Type> { typeof(Wall) }));
		if (!collideDatas.Any((CollideData cd) => currentWall.name != cd.gameObject.name))
		{
			return;
		}
		Global.breakpoint = true;
		collideDatas = Global.level.checkCollisionsShape(base.collider.shape, null).FindAll((CollideData cd) => cd.gameObject is Wall);
		Tuple<Line, CollideData> bestWallCollideData = getAllowedWallCollideDatas(collideDatas).FirstOrDefault((Tuple<Line, CollideData> cd) => cd.Item2.gameObject.name != currentWall.name);
		Global.breakpoint = false;
		if (bestWallCollideData != null)
		{
			CollideData collideData = bestWallCollideData.Item2;
			Line line = bestWallCollideData.Item1;
			if (!(collideData?.hitData?.normal ?? new Point(0f, 0f)).isZero())
			{
				initWall(collideData, line, useCooldown: true);
			}
		}
	}

	public bool isUpperPoint(Point point, List<Point> points)
	{
		int yLessThanCount = 0;
		foreach (Point p in points)
		{
			if (point.y < p.y)
			{
				yLessThanCount++;
			}
		}
		return yLessThanCount >= points.Count / 2;
	}

	public bool isLeftPoint(Point point, List<Point> points)
	{
		int xLessThanCount = 0;
		foreach (Point p in points)
		{
			if (point.x < p.x)
			{
				xLessThanCount++;
			}
		}
		return xLessThanCount >= points.Count / 2;
	}
}
