using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class Sigma1Platform : Wall
{
	public Point origin;

	public Point destination;

	public float offset;

	public float frameTime;

	public int frameIndex;

	public NavMeshNode node;

	public Point nodeOrigin;

	public Sigma1Platform(Point origin, Point destination, float offset, string nodeName)
	{
		List<Point> points = new List<Point>
		{
			origin.addxy(-16f, -5f),
			origin.addxy(16f, -5f),
			origin.addxy(16f, 5f),
			origin.addxy(-16f, 5f)
		};
		base.name = "MovingPlatform";
		base.collider = new Collider(points, isTrigger: false, null, isClimbable: true, isStatic: true, 0, new Point(0f, 0f));
		isMoving = true;
		this.origin = origin;
		this.destination = destination;
		this.offset = offset;
		node = Global.level.navMeshNodes.FirstOrDefault((NavMeshNode n) => n.name == nodeName);
		nodeOrigin = node?.pos ?? Point.zero;
	}

	public void update(int syncFrames)
	{
		frameTime += Global.spf;
		if (frameTime > 0.06f)
		{
			frameTime = 0f;
			frameIndex++;
			if (frameIndex > 3)
			{
				frameIndex = 0;
			}
		}
		syncFrames += (int)(420f * offset);
		syncFrames %= 840;
		float progress = 0f;
		if (syncFrames < 300)
		{
			progress = 1f - (float)(300 - syncFrames) / 300f;
		}
		else if (syncFrames >= 300 && syncFrames < 420)
		{
			progress = 1f;
		}
		else if (syncFrames >= 420 && syncFrames < 720)
		{
			int newSyncFrames = syncFrames - 420;
			progress = (float)(300 - newSyncFrames) / 300f;
		}
		else if (syncFrames >= 720 && syncFrames < 840)
		{
			progress = 0f;
		}
		Point moveAmount = destination.times(progress);
		Point newOrigin = origin.add(moveAmount);
		move(newOrigin);
		if (node != null)
		{
			node.pos = nodeOrigin.add(moveAmount);
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (isMoving)
		{
			Point pos = base.collider.shape.getRect().center();
			Global.sprites["platform1"].draw(frameIndex, pos.x, pos.y + 3f, 1, 1, null, 1f, 1f, 1f, 0L);
		}
	}
}
