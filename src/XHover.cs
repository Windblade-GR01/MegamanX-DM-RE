namespace MMXOnline;

public class XHover : CharState {
	public SoundWrapper sound;
	private float hoverTime;
	private int startXDir;

	public XHover() : base("hover", "hover_shoot", "", "") {
	}

	public override void update() {
		base.update();
		airCode();
		character.xDir = startXDir;
		Point inputDir = player.input.getInputDir(player);
		if (inputDir.x == (float)character.xDir) {
			if (!sprite.StartsWith("hover_forward")) {
				sprite = "hover_forward";
				shootSprite = sprite + "_shoot";
				character.changeSpriteFromName(sprite, resetFrame: true);
			}
		} else if (inputDir.x == (float)(-character.xDir)) {
			if (player.input.isHeld("jump", player)) {
				if (!sprite.StartsWith("hover_backward")) {
					sprite = "hover_backward";
					shootSprite = sprite + "_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			} else {
				character.xDir = -character.xDir;
				startXDir = character.xDir;
				if (!sprite.StartsWith("hover_forward")) {
					sprite = "hover_forward";
					shootSprite = sprite + "_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			}
		} else if (sprite != "hover") {
			sprite = "hover";
			shootSprite = sprite + "_shoot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		if (character.vel.y < 0f) {
			character.vel.y += Global.spf * Global.level.gravity;
			if (character.vel.y > 0f) {
				character.vel.y = 0f;
			}
		}
		if (character.gravityWellModifier > 1f) {
			character.vel.y = 53f;
		}
		// Hover time.
		// Hover is infinite for UA.
		if (!player.hasChip(ArmorP.Boots)) {
			hoverTime += Global.spf;
		}
		if (hoverTime > 2f || character.player.input.isPressed("jump", character.player)) {
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel = default(Point);
		startXDir = character.xDir;
		if (stateTime <= 0.1f) {
			sound = character.playSound("UAHover", forcePlay: false, sendRpc: true);
		}
	}

	public override void onExit(CharState newState) {
		if (sound != null && !sound.deleted) {
			sound.sound?.Stop();
		}
		base.onExit(newState);
		character.useGravity = true;
		RPC.stopSound.sendRpc("UAHover", character.netId);

	}
}
