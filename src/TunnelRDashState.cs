namespace MMXOnline;

public class TunnelRDashState : MaverickState {
	float dustTime = 0;
	bool wasGroundedOnce = false;
	int dashXDir = 1;
	float skidTime = 0;

	public TunnelRDashState() : base("dash", "dash_start") {
	}

	public override void update() {
		base.update();
		airControl();
		attackJump();
		dustTime += Global.spf;
		if (maverick.grounded && dustTime > 0.05f) {
			dustTime = 0f;
			new Anim(
				maverick.pos.addxy(-maverick.xDir * 10, 0f),
				"dust", 1, player.getNextActorNetId(),
				destroyOnEnd: true, sendRpc: true
			).vel = new Point(0f, -50f);
		}
		Point move = new Point(250 * maverick.xDir, 0f);
		if (!wasGroundedOnce) {
			if (maverick.commandMode != (int)MaverickModeId.TagTeam)
			wasGroundedOnce = maverick.grounded;
		} else if (
			maverick.grounded &&
			Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null
		) {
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
			return;
		}
		maverick.move(move);
		if (maverick.commandMode != (int)MaverickModeId.TagTeam && isHoldStateOver(0.5f, 1.5f, 1f, "dash")) {
			maverick.changeToIdleOrFall();
		}
		if (maverick.commandMode == (int)MaverickModeId.TagTeam && !input.isHeld("dash", player)) {
			maverick.changeToIdleOrFall();
		}
		if (maverick.ctfFlag != null) {
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		dashXDir = maverick.xDir;
	}
}
