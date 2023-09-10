namespace MMXOnline;

public class ArmoredARollExitState : MaverickState {
	public ArmoredARollExitState() : base("roll_exit", "") {
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		maverick.vel.y = -200f;
		maverick.frameSpeed = 0f;
	}

	public override void onExit(MaverickState newState) {
		base.onExit(newState);
		(maverick as ArmoredArmadillo).aiRollCooldown = ArmoredArmadillo.maxAiRollCooldown;
	}

	public override void update() {
		base.update();
		airMove();
		if (base.player == null) {
			return;
		}
		maverick.stopCeiling();
		if (maverick.vel.y > 0f) {
			maverick.frameSpeed = 1f;
		}
		if (maverick.grounded) {
			maverick.changeState(new MIdle());
		} else if (maverick.isAnimOver()) {
			maverick.changeState(new MFall());
		}
	}
}
