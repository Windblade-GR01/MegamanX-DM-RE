namespace MMXOnline;

public class TunnelRDashState : MaverickState {
	private float dustTime;

	public TunnelRDashState()
		: base("dash", "dash_start") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		airCode();
		dustTime += Global.spf;
		if (maverick.grounded && dustTime > 0.05f) {
			dustTime = 0f;
			new Anim(maverick.pos.addxy(-maverick.xDir * 10, 0f), "dust", 1, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).vel = new Point(0f, -50f);
		}
		Point move = new Point(250 * maverick.xDir, 0f);
		if (maverick.grounded && Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null) {
			maverick.changeToIdleOrFall();
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, move.x * Global.spf * 2f, -5f);
		if (collideData != null && collideData.isSideWallHit()) {
			maverick.playSound("crash", forcePlay: false, sendRpc: true);
			maverick.shakeCamera(sendRpc: true);
			maverick.changeToIdleOrFall();
			return;
		}
		if (inTransition()) {
			move.x = (48 * maverick.xDir);
			maverick.move(move);
		}
		maverick.move(move);
		if (isHoldStateOver(0.5f, 1.5f, 1f, "dash")) {
			maverick.changeToIdleOrFall();
		}
	}
}
