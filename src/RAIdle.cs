namespace MMXOnline;

public class RAIdle : RideArmorState {
	private float attackCooldown;
	private bool isLanding = false;

	public RAIdle(string transitionSprite = "", bool isLanding = false)
		: base("ridearmor_idle", "ridearmor_attack", "ridearmor_carry", transitionSprite) {
		this.isLanding = isLanding;
	}

	public override void update() {
		base.update();
		if ((inTransition() && (!(transitionSprite == "frog_land") || rideArmor.frameIndex <= 1)) ||
			character == null ||
			(character.charState is not InRideArmor && !character.isVileMK5 &&
				!rideArmor.checkMK1Platform(character)
			)
		) {
			return;
		}
		Helpers.decrementTime(ref attackCooldown);
		if (rideArmor.raNum == 1 &&
			base.player.input.isHeld("shoot", base.player) &&
			!rideArmor.isAttacking() &&
			!base.character.isInvulnBS.getValue()
		) {
			shootHeldTime += Global.spf;
			if (shootHeldTime > 0.5f && !rideArmor.isHiding()) {
				shootHeldTime = 0f;
				rideArmor.chainSoundTime = 1f;
				rideArmor.changeState(new RAChainCharge(), forceChange: true);
			}
		}
		if (rideArmor.isAttacking()) {
			shootHeldTime = 0f;
		}
		if (base.character.ctfFlag == null &&
			base.player != null && base.player.isVile
		) {
			if (base.player.input.isHeld("down", base.player)) {
				(base.character.charState as InRideArmor)?.setHiding(isHiding: true);
				//commonGroundCode();
			} else {
				(base.character.charState as InRideArmor)?.setHiding(isHiding: false);
			}
		}
		bool jumpHeld = player.input.isHeld("jump", base.player);
		bool dashHeld = player.input.isHeld("dash", base.player) &&
			(!rideArmor.isMkvPiloting() || rideArmor.isNeutral) &&
			character.ctfFlag == null;

		if (jumpHeld && rideArmor.raNum == 3 && base.character.ctfFlag == null && !rideArmor.isHiding()) {
			if (rideArmor.consecutiveJumpTimeout > 0f && base.character.ctfFlag == null && !rideArmor.isUnderwater()) {
				rideArmor.consecutiveJumpTimeout = 0f;
				rideArmor.consecutiveJump++;
			}
			string sound = "frogjumpX3";
			float modifier2 = 1f;
			if (rideArmor.consecutiveJump == 1) {
				sound = "frogjump2X3";
				modifier2 = 1.25f;
			} else if (rideArmor.consecutiveJump == 2) {
				sound = "frogjump3X3";
				modifier2 = 1.5f;
			}
			if (dashHeld) {
				modifier2 *= 0.75f;
			}
			rideArmor.playSound(sound);
			rideArmor.vel.y = (0f - rideArmor.getJumpPower()) * 1.5f * modifier2;
			rideArmor.changeState(new RAJump(isLeapFrog: false, dashHeld));
			return;
		}
		if ((base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player))
			&& !rideArmor.isAttacking() && !(rideArmor.raNum == 3 && rideArmor.isHiding())
		) {
			if (base.player.input.isHeld("left", base.player)) {
				rideArmor.xDir = -1;
			}
			if (base.player.input.isHeld("right", base.player)) {
				rideArmor.xDir = 1;
			}
			if (rideArmor.raNum == 3) {
				//dashHeld = base.player.input.isHeld("dash", base.player) && base.character.flag == null;
				float modifier = (dashHeld ? 0.75f : 1f);
				rideArmor.playSound("ridejumpX3");
				rideArmor.vel.y = (0f - rideArmor.getJumpPower()) * modifier;
				rideArmor.changeState(new RAJump(isLeapFrog: true, dashHeld));
				return;
			}
			rideArmor.changeState(new RARun());
		}
		else if (rideArmor.raNum == 3 && !rideArmor.isAttacking() && rideArmor.isHiding()) {
			int iDir = (int)player.input.checkXDir(player);
			if (iDir != 0) {
				rideArmor.xDir = iDir;
			}
		}
		groundCode();
		if (player.input.isPressed("dash", player)) {
			if (rideArmor.canDash()) {
				rideArmor.changeState(new RADash());
			} else if (rideArmor.canDoFailedDash()) {
				rideArmor.changeState(new RADashMkvFail());
			}
		}
		if (Global.level.gameMode.isOver && base.player != null && base.character != null && Global.level.gameMode.playerWon(base.player) && base.player.isVile && base.character.rideArmor != null) {
			if (base.character.charState is InRideArmor inRideArmor) {
				inRideArmor.setHiding(isHiding: false);
			}
			rideArmor.changeState(new RATaunt());
		}
	}
	public override void onEnter(RideArmorState oldState) {
		base.onEnter(oldState);
		if (rideArmor.ownedByLocalPlayer == true && rideArmor.player != null && isLanding && rideArmor.raNum != 3) {
			new RideStompProj(
				new Point(rideArmor.pos.x, rideArmor.pos.y), rideArmor.xDir,
				rideArmor.raNum,
				rideArmor.player, rideArmor.player.getNextActorNetId(), true
			);
			isLanding = false;
		}
	}
}
