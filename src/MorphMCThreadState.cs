namespace MMXOnline;

public class MorphMCThreadState : MaverickState
{
	private MorphMCThreadProj proj;

	private Point projOffset;

	public MorphMCThreadState()
		: base("idle", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();

		CollideData hit = Global.level.checkCollisionActor(maverick, 0f, -10f);
		if (proj == null && !(hit?.gameObject is Wall wall && !wall.topWall)) {
			proj = new MorphMCThreadProj(
				maverick.weapon, maverick.getFirstPOIOrDefault(),
				1, base.player, base.player.getNextActorNetId(), rpc: true
			);
			projOffset = maverick.getFirstPOIOrDefault() - maverick.pos;
		}
		if (proj == null || proj.destroyed) {
			if (proj != null && proj.destroyed) {
				maverick.changeToIdleOrFall();
				return;
			}
		}
		proj.pos = (proj.pos - proj.origin) + projOffset + maverick.pos;
		proj.origin = projOffset + maverick.pos;

		if (base.input.isPressed("dash", base.player)) {
			proj.reverse();
		}
		if (proj.hitCeiling) {
			Point latchPos = new Point(maverick.pos.x, proj.pos.y);
			(maverick as MorphMothCocoon).setLatchPos(latchPos);
			float latchDestY = (maverick.getFirstPOIOrDefault().y + latchPos.y) / 2f + 10f;
			maverick.changeState(new MorphMCLatchState(latchDestY));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
	}
}
