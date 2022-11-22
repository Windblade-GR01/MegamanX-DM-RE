using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SpawnPoint
{
	public string name;

	public Point pos;

	public int xDir;

	public int alliance;

	public SpawnPoint(string name, Point point, int xDir, int alliance)
	{
		this.name = name;
		pos = point;
		this.xDir = ((xDir == 0) ? 1 : xDir);
		this.alliance = alliance;
	}

	public bool occupied()
	{
		if (Global.level.is1v1() || Global.level.isTraining())
		{
			return false;
		}
		if (getActorsInRadius(pos, 30f).Count > 0)
		{
			return true;
		}
		return false;
	}

	public List<Actor> getActorsInRadius(Point pos, float radius)
	{
		List<Actor> actors = new List<Actor>();
		foreach (GameObject gameObject in Global.level.gameObjects)
		{
			if (gameObject is Character chr && chr.abstractedActor().pos.distanceTo(pos) < radius)
			{
				actors.Add(chr);
			}
		}
		return actors;
	}

	public float getGroundY()
	{
		CollideData hit = Global.level.raycast(pos, pos.addxy(0f, 60f), new List<Type> { typeof(Wall) });
		if (hit == null)
		{
			return 0f;
		}
		return hit.hitData.hitPoint.Value.y - 1f;
	}
}
