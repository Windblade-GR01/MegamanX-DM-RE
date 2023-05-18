namespace MMXOnline;

public class TacticalRoll : CharState {
	public float dashTime;

	public int initialDashDir;
	
	public bool keepRolling = true;

	public TacticalRoll()
		: base("roll", "", "") {
	}

	public override void onEnter(CharState oldState) {
		character.subTankCooldown = Character.subTankCooldownMax;
		base.onEnter(oldState);
		character.isDashing = true;
		initialDashDir = character.xDir;
		if (player.input.isHeld("left", base.player)) {
			initialDashDir = -1;
		} else if (player.input.isHeld("right", base.player)) {
			initialDashDir = 1;
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
	}

	public override void update() {
		base.update();
		if (keepRolling && !player.input.isHeld("dash", player)) {
			keepRolling = false;
		}
		if (character.isAnimOver()) {
			if (keepRolling) {
				character.sprite.frameIndex = 0;
				character.sprite.frameTime = 0;
				character.sprite.animTime = 0;

				int inputDir = (int)player.input.checkXDir(player);
				if (inputDir != 0) {
					character.xDir = inputDir;
					initialDashDir = inputDir;
				}
			} else {
				character.changeToIdleOrFall();
			}
		} else if (character.frameIndex < 4 || keepRolling) {
			float speedMul = 1.25f;
			if (character.frameIndex >= 4) {
				speedMul = 1f;
			}
			dashTime += Global.spf;
			Point move = new Point(0f, 0f);
			move.x = character.getRunSpeed() * character.getDashSpeed() * (float)initialDashDir * speedMul;
			character.move(move);
			if ((double)stateTime > 0.1) {
				stateTime = 0f;
			}
			if (character.grounded && player.input.isPressed("jump", player)) {
				character.vel.y = -300;
			}
		}
	}
}
