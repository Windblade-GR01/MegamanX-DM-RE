namespace MMXOnline;

public class MJump : MaverickState {
	private new int jumpFramesHeld;

	public bool fromCling;

	public MaverickState followUpAiState;

	private float wallKickMultiplier = 0.5f;

	bool releasedJump = false;

	public MJump(
		MaverickState followUpAiState = null, bool isWallKick = false
	) : base(
		"jump", ""
	) {
		this.followUpAiState = followUpAiState;
		if (!isWallKick) {
			wallKickMultiplier = 1;
		}
		canActAir = true;
	}

	public override void update() {
		base.update();

		if (maverick.vel.y * maverick.getYMod() > 0f) {
			maverick.changeState(followUpAiState ?? new MFall());
			return;
		}
		if (!isAI && !releasedJump &&
			!maverick.input.isHeld("jump", player) &&
			maverick.vel.y * maverick.getYMod() < 1
		) {
			maverick.vel.y *= 0.5f;
			releasedJump = true; 
		}
		airCode();
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		maverick.playSound("jump", sendRpc: true);
	}
}
