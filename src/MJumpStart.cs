namespace MMXOnline;

public class MJumpStart : MaverickState {
	private new float jumpFramesHeld;

	private float preJumpFramesHeld;

	private const float maxPreJumpFrames = 4f;

	private new const float maxJumpFrames = 2f;

	private float additionalJumpPower;

	public MJumpStart(float additionalJumpPower = 1f) : base("jump_start", "") {
		this.additionalJumpPower = additionalJumpPower;
		canActAir = true;
		usesDefaultLand = true;
	}

	public override void update() {
		base.update();
		float xDir = maverick.checkXDir();

		if (maverick is BoomerKuwanger || (maverick is OverdriveOstrich oo && oo.deltaPos.magnitude > 100f * Global.spf)) {
			maverick.changeState(new MJump());
			return;
		}
		if (maverick is NeonTiger nt && nt.isDashing) {
			NeonTPounceState jumpState = new NeonTPounceState();
			maverick.canUseAirRisingAttacks = false;
			maverick.changeState(jumpState);
			return;
		}
		if (maverick.isAnimOver() || stateTime > Global.spf * maxJumpFrames) {
			maverick.changeState(new MJump());
			return;
		}
		if (xDir != 0) {
			maverick.xDir = (int)xDir;
			maverick.move(new Point(xDir * maverick.getRunSpeed(), 0));
		}
	}

	public new float getJumpModifier() {
		float minHeight = 1f;
		float maxHeight = 1.25f;
		return minHeight + (maxHeight - minHeight) * Helpers.clamp01((jumpFramesHeld + preJumpFramesHeld) / 6f);
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState) {
		if (maverick is NeonTiger nt && nt.isDashing) {
			maverick.vel.y = -maverick.getJumpPower() * maverick.getYMod() * 0.8f;
		} else {
			maverick.vel.y = -maverick.getJumpPower() * maverick.getYMod() * additionalJumpPower;
		}
		maverick.grounded = false;
		maverick.playSound("jump", sendRpc: true);
		base.onExit(newState);
	}
}
