using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MovingPlatform : Wall
{
	public Sprite sprite;

	public Sprite idleSprite;

	public Point origin;

	public float moveSpeed;

	public float timeOffset;

	public List<Point> movePoints = new List<Point>();

	public List<float> moveWaitTimes = new List<float>();

	public float period;

	public string nodeName;

	public NavMeshNode node;

	public Point nodeOriginOffset;

	public string killZoneName;

	public KillZone killZone;

	public string crackedWallName;

	public CrackedWall linkedCrackedWall;

	public long zIndex;

	public bool flipXOnMoveLeft;

	public bool flipYOnMoveUp;

	private int xDirToUse = 1;

	private int yDirToUse = 1;

	private bool once;

	private Point? lastSyncPos;

	public MovingPlatform(string spriteName, string idleSpriteName, Point origin, string moveData, float moveSpeed, float timeOffset, string nodeName, string killZoneName, string crackedWallName, long zIndex, bool flipXOnMoveLeft, bool flipYOnMoveUp)
	{
		base.name = "MovingPlatform";
		isMoving = true;
		sprite = Global.sprites[spriteName].clone();
		idleSprite = ((!string.IsNullOrEmpty(idleSpriteName)) ? Global.sprites[idleSpriteName].clone() : null);
		Rect rect = sprite.hitboxes[0].shape.getRect();
		origin = origin.addxy((0f - rect.w()) / 2f, (0f - rect.h()) / 2f);
		this.origin = origin;
		updateCollider(origin);
		this.moveSpeed = moveSpeed;
		this.timeOffset = timeOffset;
		this.nodeName = nodeName;
		this.killZoneName = killZoneName;
		this.crackedWallName = crackedWallName;
		this.zIndex = zIndex;
		this.flipXOnMoveLeft = flipXOnMoveLeft;
		this.flipYOnMoveUp = flipYOnMoveUp;
		string[] array = moveData.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] pieces = array[i].Split(',');
			if (pieces.Length == 3)
			{
				float x = float.Parse(pieces[0]);
				float y = float.Parse(pieces[1]);
				float t = float.Parse(pieces[2]);
				movePoints.Add(new Point(origin.x + x, origin.y + y));
				moveWaitTimes.Add(t);
			}
		}
		period = getPeriod();
	}

	public void update(float globalSyncTime)
	{
		if (!once)
		{
			once = true;
			node = Global.level.navMeshNodes.FirstOrDefault((NavMeshNode n) => n.name == nodeName);
			if (node != null)
			{
				node.movingPlatform = this;
				nodeOriginOffset = node.pos.subtract(origin);
			}
			killZone = Global.level.gameObjects.FirstOrDefault((GameObject n) => n.name == killZoneName) as KillZone;
		}
		if (idleSprite != null && deltaMove.isZero())
		{
			idleSprite.update();
		}
		else
		{
			sprite.update();
		}
		Point syncPos;
		if (!lastSyncPos.HasValue)
		{
			syncPos = getSyncPos(globalSyncTime % period);
			lastSyncPos = syncPos;
		}
		globalSyncTime += timeOffset;
		syncPos = getSyncPos(globalSyncTime % period);
		Point deltaPos = syncPos.subtract(lastSyncPos.Value);
		changePos(syncPos);
		killZone?.move(deltaPos);
		linkedCrackedWall?.move(deltaPos);
		lastSyncPos = syncPos;
		if (node != null)
		{
			node.pos = syncPos.add(nodeOriginOffset);
		}
	}

	public void updateCollider(Point pos)
	{
		List<Point> points = new List<Point>();
		foreach (Point point in sprite.hitboxes[0].shape.points)
		{
			points.Add(pos.add(point));
		}
		base.collider = new Collider(points, sprite.hitboxes[0].isTrigger, null, isClimbable: true, isStatic: false, HitboxFlag.None, new Point(0f, 0f));
	}

	public float getPeriod()
	{
		float period = 0f;
		for (int i = 0; i < movePoints.Count; i++)
		{
			int nextI = ((i != movePoints.Count - 1) ? (i + 1) : 0);
			Point cur = movePoints[i];
			Point dest = movePoints[nextI];
			float timeToReachDest = cur.distanceTo(dest) / moveSpeed;
			period += timeToReachDest + moveWaitTimes[i];
		}
		return period;
	}

	public Point getSyncPos(float syncTime)
	{
		for (int i = 0; i < movePoints.Count; i++)
		{
			syncTime -= moveWaitTimes[i];
			if (syncTime <= 0f)
			{
				return movePoints[i];
			}
			int nextI = ((i != movePoints.Count - 1) ? (i + 1) : 0);
			Point cur = movePoints[i];
			Point dest = movePoints[nextI];
			float timeToReachDest = cur.distanceTo(dest) / moveSpeed;
			float remainingSyncTime = syncTime;
			syncTime -= timeToReachDest;
			if (syncTime <= 0f)
			{
				float progress = Helpers.clamp01(remainingSyncTime / timeToReachDest);
				return cur.add(cur.directionTo(dest).times(progress));
			}
		}
		return origin;
	}

	public void changePos(Point newOrigin)
	{
		Point oldPos = base.collider.shape.points[0];
		Global.level.removeGameObject(this);
		updateCollider(newOrigin);
		Global.level.addGameObject(this);
		Point newPos = base.collider.shape.points[0];
		deltaMove = new Point(newPos.x - oldPos.x, newPos.y - oldPos.y);
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Point pos = base.collider.shape.getRect().center();
		Frame currentFrame = sprite.getCurrentFrame();
		Sprite spriteToUse = sprite;
		if (idleSprite != null && deltaMove.isZero())
		{
			spriteToUse = idleSprite;
		}
		if (flipXOnMoveLeft && deltaMove.x < 0f)
		{
			xDirToUse = -1;
		}
		if (flipXOnMoveLeft && deltaMove.x > 0f)
		{
			xDirToUse = 1;
		}
		if (flipYOnMoveUp && deltaMove.y < 0f)
		{
			yDirToUse = -1;
		}
		if (flipYOnMoveUp && deltaMove.y > 0f)
		{
			yDirToUse = 1;
		}
		spriteToUse.draw(spriteToUse.frameIndex, pos.x + currentFrame.offset.x, pos.y + currentFrame.offset.y, xDirToUse, yDirToUse, null, 1f, 1f, 1f, zIndex);
	}
}
