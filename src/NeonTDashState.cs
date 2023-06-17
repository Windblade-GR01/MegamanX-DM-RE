namespace MMXOnline;

public class NeonTDashState : MaverickState {
	private float dustTime;

	public NeonTDashState()
		: base("dash", "") {
		triggerAiCooldown = false;
	}

	public override void update() {
		base.update();
		Helpers.decrementTime(ref dustTime);
		if (dustTime == 0f) {
			new Anim(maverick.pos.addxy(-maverick.xDir * 27, 0f), "dust", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			dustTime = 0.075f;
		}
		if (base.input.isPressed("jump", base.player)) {
			maverick.changeState(new MJumpStart());
			maverick.canUseAirRisingAttacks = false;
			return;
		}
		Point move = new Point(250 * maverick.xDir, 0f);
		if (Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null) {
			maverick.changeToIdleOrFall();
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, move.x * Global.spf * 2f, -5f);
		if (collideData != null && collideData.isSideWallHit()) {
			maverick.changeToIdleOrFall();
			return;
		}
		maverick.move(move);
		if (base.input.isPressed("shoot", base.player) || base.isAI) {
			maverick.changeState(new NeonTDashClawState());
		} else if (isHoldStateOver(0.1f, 0.6f, 0.4f, "dash"))
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		(maverick as NeonTiger).isDashing = true;
		maverick.playSound("dash", sendRpc: true);
	}
}

public class NeonTAirDashState : MaverickState {
	private float dustTime;

	public NeonTAirDashState()
		: base("dash", "") {
		triggerAiCooldown = false;
	}

	public override void update() {
		base.update();
		Point move = new Point(250 * maverick.xDir, 0f);
		maverick.move(move);
		if (base.input.isPressed("shoot", base.player) || base.isAI) {
			maverick.changeState(new NeonTDashClawState(true));
		} else if (isHoldStateOver(0.1f, 0.6f, 0.4f, "dash")) {
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		(maverick as NeonTiger).isDashing = true;
		maverick.playSound("dash", sendRpc: true);
		maverick.useGravity = false;
		maverick.vel.y = 0;
		maverick.canUseAirRisingAttacks = false;
	}

	public override void onExit(MaverickState newState) {
		(maverick as NeonTiger).isDashing = false;
		maverick.useGravity = true;
		base.onExit(newState);
	}
}
