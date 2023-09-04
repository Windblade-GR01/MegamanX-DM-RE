namespace MMXOnline;

public class FlameMJumpPressState : MaverickState {
	bool startFall;

	public FlameMJumpPressState()
		: base("fall") {
	}

	public override void update() {
		base.update();
		if (!startFall && stateTime > 0.125) {
			maverick.vel.y = 300;
			startFall = true;
		}
		if (player != null && maverick.grounded) {
			landingCode();
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		maverick.vel.y = -350;
		canLandCustom = false;
	}
}
