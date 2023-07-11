namespace MMXOnline;

public class ForceHover : CharState {
	public SoundWrapper sound;
	private float hoverTime;
	private int startXDir;

	public ForceHover() : base("hover", "hover_shoot", "", "") {
	}

	public override void update() {
		base.update();
		airCode();
		character.xDir = startXDir;
		Point inputDir = player.input.getInputDir(player);

		// Sprite change.
		if (inputDir.x == character.xDir) {
			if (!sprite.StartsWith("force_hov_forward")) {
				sprite = "force_hov_forward";
				shootSprite = sprite + "_shoot";
				character.changeSpriteFromName(sprite, resetFrame: true);
			}
		} else if (inputDir.x == -character.xDir) {
			if (player.input.isHeld("jump", player)) {
				if (!sprite.StartsWith("hover_forward")) {
					sprite = "hover_forward";
					shootSprite = sprite + "_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			} else {
				character.xDir = -character.xDir;
				startXDir = character.xDir;
				if (!sprite.StartsWith("force_hov_forward")) {
					sprite = "force_hovering_forward";
					shootSprite = sprite + "_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			}
		} else if (sprite != "force_hov" && player.hasBootsArmor((int)ArmorId.Force)) {
			sprite = "force_hov";
			shootSprite = sprite + "_shoot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		// For Graity Well and MoveZones.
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

public class ForceNovaStrikeState : CharState {
	private int leftOrRight = 1;
	private float speedMultiplier = 1f;

	public ForceNovaStrikeState() : base("nova_strike_start", "", "", "") {
		immuneToWind = true;
	}

	public override void update() {
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		CollideData hit;
		if (sprite == "nova_strike_start") {
			if (stateTime < 0.266f) {
				character.move(new Point(character.xDir * 50, character.yDir * -65));
			}
			if (character.isAnimOver()) {
				sprite = "nova_strike";
				character.playSound("NovaStrikeX4", forcePlay: false, sendRpc: true);
				character.changeSpriteFromName(sprite, resetFrame: true);
			}
		} else if (!character.tryMove(
			new Point(character.xDir * 350f * (float)leftOrRight * (float)speedMultiplier, 0), out hit
		)) {
			player.character.changeToIdleOrFall();
		}
		else if (character.flag != null) {
			player.character.changeToIdleOrFall();
		}
		else if (stateTime > 0.73f / speedMultiplier) {
			player.character.changeToIdleOrFall();
			character.dashedInAir++;
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.playSound("wallkick");
		character.grounded = false;
		player.character.useGravity = false;
		player.character.vel.y = 0f;
		player.character.stopCharge();
		character.specialState = (int)SpecialStateIds.ForceNovaStrike;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		player.character.yDir = 1;
		player.character.useGravity = true;
		character.specialState = (int)SpecialStateIds.None;
	}
}