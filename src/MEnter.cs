using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MEnter : MaverickState
{
	public float destY;
	public bool isRecall;

	public MEnter(Point destPos, bool isRecall = false) : base("enter", "") {
		destY = destPos.y;
		this.isRecall = isRecall;
		usesDefaultLand = true;
		canStompLand = false;
	}

	public override void update()
	{
		base.update();
		maverick.alpha = Helpers.clamp01(stateTime * 2f);
		maverick.incPos(new Point(0f, 2 * maverick.vel.y * Global.spf));
		maverick.vel.y += 800f * Global.spf;
		if (maverick.pos.y >= destY)
		{
			if (maverick.vel.y > 255) {
				maverick.vel.y = 255;
			}
			maverick.changePos(new Point(maverick.pos.x, MathF.Ceiling(destY)));

			if (maverick.commandMode == (int)MaverickModeId.TagTeam) {
				List<Point> points = new List<Point>();
				points.Add(maverick.pos.addxy(-5, -5));
				points.Add(maverick.pos.addxy(5, -5));
				points.Add(maverick.pos.addxy(5, 5));
				points.Add(maverick.pos.addxy(-5, 5));
				Shape shape = new Shape(points);
				List<CollideData> colideDatas = Global.level.checkCollisionsShape(shape, null);

				if (colideDatas.Any((CollideData cs) => cs.isGroundHit())) {
					maverick.grounded = true;
					maverick.changeState(new MIdle(), true);
				} else {
					maverick.grounded = false;
					maverick.changeToIdleFallOrFly();
				}
			}
			else if (maverick is DrDoppler) {
				maverick.changeState(new DrDopplerUncoatState(), ignoreCooldown: true);
			}
			else {
				landingCode();
			}
		}
	}

	public Point getDestPos()
	{
		return new Point(maverick.pos.x, destY);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.isFlying = false;
		maverick.useGravity = false;
		maverick.dashSpeed = 1;
		maverick.alpha = 0f;
		if (!isRecall && maverick.commandMode == (int)MaverickModeId.Summoner) {
			maverick.aiCooldown = 1.5f;
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.alpha = 1f;
	}
}

public class MNull : MaverickState {
	public MNull() : base("enter", "") {
		usesDefaultLand = true;
	}
}
