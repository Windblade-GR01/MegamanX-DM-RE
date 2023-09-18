namespace MMXOnline;

public class HexaInvoluteState : CharState {
	private HexaInvoluteProj proj;

	private bool startGrounded;

	private float ammoTime;

	public HexaInvoluteState()
		: base("super", "", "", "") {
		superArmor = true;
		immuneToWind = false;
		invincible = true;
		isVileAttack = true;
	}

	public override void update() {
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		if (startGrounded) {
			_ = once;
		}
		if (!once && character.frameIndex >= 2) {
			once = true;
			proj = new HexaInvoluteProj(
				new HexaInvoluteWeapon(), character.getFirstPOIOrDefault(), 1,
				player, player.getNextActorNetId(), rpc: true
			);
		}
		if (proj != null) {
			character.usedAmmoLastFrame = true;
			Helpers.decrementTime(ref ammoTime);
			if (ammoTime == 0f) {
				ammoTime = 0.1f;
				player.vileAmmo -= 1f;
			}
		}
		if (player.vileAmmo <= 0f || (player.input.isPressed("special1", player) && stateTime > 1f)) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		character.shiningSparkStacks = 0;
		base.onEnter(oldState);
		if (character.grounded) {
			startGrounded = true;
		}
		character.useGravity = false;
		character.grounded = false;
		character.stopMoving();
		character.vileHoverTime = character.vileMaxHoverTime;
		character.getOffMK5Platform();
	}

	public override void onExit(CharState newState) {
		character.shiningSparkStacks = 0;
		player.vileAmmo = 0;
		character.vileAmmoRechargeCooldown = 0.5f;
		character.vileHoverTime = character.vileMaxHoverTime;
		base.onExit(newState);
		proj?.destroySelf();
		character.useGravity = true;
	}
}
