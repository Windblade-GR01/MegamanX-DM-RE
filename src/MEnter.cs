using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MEnter : MaverickState
{
	public float destY;

	public MEnter(Point destPos)
		: base("enter", "")
	{
		destY = destPos.y;
	}

	public override void update()
	{
		base.update();
		maverick.alpha = Helpers.clamp01(stateTime * 2f);
		maverick.incPos(new Point(0f, maverick.vel.y * Global.spf));
		maverick.vel.y += 800f * Global.spf;
		if (maverick.pos.y >= destY)
		{
			maverick.changePos(new Point(maverick.pos.x, MathF.Ceiling(destY)));

			if (maverick.commandMode == (int)MaverickModeId.TagTeam) {
				List<Point> points = new List<Point>();
				points.Add(maverick.pos.addxy(-5, -5));
				points.Add(maverick.pos.addxy(5, -5));
				points.Add(maverick.pos.addxy(5, 5));
				points.Add(maverick.pos.addxy(-5, 5));
				Shape shape = new Shape(points);
				List<CollideData> colideDatas = Global.level.checkCollisionsShape(shape, null);

				if (colideDatas.Any((CollideData cs) => cs.isTrigger)) {
					maverick.changeToIdleFallOrFly();
				} else {
					maverick.grounded = true;
					maverick.changeState(new MIdle(), true);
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
		canLandCustom = false;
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

	}
}