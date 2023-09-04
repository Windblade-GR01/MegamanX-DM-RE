namespace MMXOnline;

public partial class Character : Actor, IDamagable {

	public void updateZeroGroundCommands() {
		// Some checks used for inputs.
		int attackDir = getZeroAttackYDir();
		bool isLanding = sprite.name.EndsWith("_land") && sprite.name != "zero_land";
		bool spcPressed = player.input.isPressed("special1", player);
		bool attackPressed = player.input.isPressed("shoot", player);
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;
		// ----------------------------------------
		// Special commands.
		if (attackDir == -1 && !isLanding && updateZeroGroundUpCommands()) { return; }
		if (attackDir == 1 && updateZeroDownSpCommands()) { return; }
		if (attackDir == 0 && updateZeroGroundSpecials()) { return; }
		// ----------------------------------------------------------------------
		// Normal commands.
		if (attackPressed && !isLanding && charState.attackSprite != "") {
			if (stockedCharge >= 1) {
				doubleBusterDone = false;
				changeState(new ZeroDoubleBuster(isSecond: true, isPinkCharge: false), forceChange: true);
				return;
			}
			else if (stockedXSaber >= 1 && xSaberCooldown == 0f) {
				xSaberCooldown = 1f;
				turnToInput(player.input, player);
				stockSaber(addCharge: false);
				changeState(new ZSaberProjSwingState(grounded, true), forceChange: true);
				return;
			}
			if (player.hasKnuckle()) {
				if (attackDir == 1 &&
					(charState is Crouch || charState is Dash || charState is Run) &&
					dashAttackCooldown <= 0f
				) {
					changeState(new ZeroSpinKickState(), true); return;
				}
				if (charState is Dash) {
					slideVel = (float)xDir * getDashSpeed() * getRunSpeed() / 1.5f;
				}
				changeState(new ZeroPunch1(), true); return;
			} else {
				if (charState is Dash && dashAttackCooldown <= 0f) {
					slideVel = (float)xDir * getDashSpeed() * getRunSpeed();
					changeState(new ZeroSlashDash(), true); return;
				}
				if (attackDir == 1) {
					changeState(new ZeroSlashCrouch(), true); return;
				}
				changeState(new ZeroSlash1(), true);
			}
		}
	}

	public bool updateZeroGroundSpecials() {
		if (!player.input.isPressed("special1", player)) {
			return false;
		}
		if (reversedGravity && hyorogaCooldown <= 0 && !isAttacking()) {
			hyorogaCooldown = 1.25f;
			changeState(new HyorogaState(), true);
			return true;
		} else if (!reversedGravity) {
			bool isLanding = sprite.name.EndsWith("_land") && sprite.name != "zero_land";

			if (!isAttacking() && !isLanding) {
				if (charState is Dash) {
					slideVel = (float)xDir * getDashSpeed() * getRunSpeed();
				} else {
					turnToInput(player.input, player);
				}
				player.raijingekiWeapon.attack(this);				
			} else {
				player.raijingekiWeapon.attack2(this);
			}
			return true;
		}
		return false;
	}

	public bool updateZeroGroundUpCommands() {
		if (ryuenjinCooldown > 0f) {
			return false;
		}
		bool spcPressed = player.input.isPressed("special1", player);
		bool attackPressed = player.input.isPressed("shoot", player);
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;

		if (spcPressed || lenientAttackPressed) {
			turnToInput(player.input, player);
			changeState(
				new Ryuenjin(
					lenientAttackPressed ? player.zeroUppercutWeaponA : player.zeroUppercutWeaponS,
					isUnderwater()
				),
				forceChange: true
			);
			return true;
		}
		return false;
	}

	public bool updateZeroDownSpCommands() {
		if (rakuhouhaCooldown > 0 || !player.input.isPressed("special1", player)) {
			return false;
		}
		if (player.hasKnuckle()) {
			return updateZeroPunchyGiga();
		} else if (player.zeroGigaAttackWeapon.ammo < player.zeroGigaAttackWeapon.getAmmoUsage(0)) {
			return false;
		}
		turnToInput(player.input, player);
		player.zeroGigaAttackWeapon.addAmmo(0f - player.zeroGigaAttackWeapon.getAmmoUsage(0), player);
		if (player.zeroGigaAttackWeapon is RekkohaWeapon) {
			changeState(new Rekkoha(player.zeroGigaAttackWeapon), forceChange: true);
		} else {
			changeState(new Rakuhouha(player.zeroGigaAttackWeapon), forceChange: true);
		}
		return true;
	}

	public bool updateZeroPunchyGiga() {
		turnToInput(player.input, player);
		bool isHyperZero = (isBlackZero() || isAwakenedZero() || isNightmareZero);
		if (isHyperZero && player.zeroGigaAttackWeapon.ammo >= player.zeroGigaAttackWeapon.getAmmoUsage(0)) {
			player.zeroGigaAttackWeapon.addAmmo(0f - player.zeroGigaAttackWeapon.getAmmoUsage(0), player);
			changeState(new Rakuhouha(player.zeroGigaAttackWeapon), forceChange: true);
			return true;
		}
		changeState(new MaverickGigaAttack(), forceChange: true);
		return true;
	}

	public int getZeroAttackYDir() {
		int yDirPressed = 0;
		if (player.input.isHeld("up", player)) {
			yDirPressed--;
		}
		if (player.input.isHeld("down", player)) {
			yDirPressed++;
		}
		if (reversedGravity) {
			yDirPressed *= -1;
		}
		return yDirPressed;
	}

	// ----------------------------------------------------------------------
	// Air attacks.
	public void updateZeroAirCommands() {
		// Some checks used for inputs.
		int yDirPressed = getZeroAttackYDir();
		bool spcPressed = player.input.isPressed("special1", player);
		bool attackPressed = player.input.isPressed("shoot", player);
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;
		bool canCancel = (
			sprite.name == "zero_attack_air" && sprite.frameIndex > 6 ||
			sprite.name == "zero_attack_air2" && sprite.frameIndex > 0
		);
		// ----------------------------------------------------------------------
		if (yDirPressed == 1 && hyouretsuzanCooldown <= 0f
			&& (lenientAttackPressed || spcPressed)
			&& (!isAttacking() || canCancel)
		) {
			if (!player.hasKnuckle()) {
				Weapon attackWeapon = lenientAttackPressed ? player.zeroDownThrustWeaponA : player.zeroDownThrustWeaponS;
				changeState(new Hyouretsuzan(attackWeapon), true);
				return;
			} else {
				changeState(new DropKickState(), forceChange: true);
				return;
			}
		}
		// ----------------------------------------------------------------------
		if ((attackPressed || spcPressed) && charState.attackSprite != "" && !isAttacking()) {
			if (stockedXSaber >= 1 && xSaberCooldown == 0f) {
				xSaberCooldown = 1f;
				stockSaber(addCharge: false);
				changeState(new ZSaberProjSwingState(grounded, true), forceChange: true);
				return;
			}
			changeState(new Fall(), forceChange: true);
			if (player.hasKnuckle()) {
				doZeroGenericAttack(charState.attackSprite, "punch1"); return;
			}
			if ((spcPressed && (!Options.main.swapAirAttacks || player.zeroAirSpecialWeapon.type == 0))
				|| (attackPressed && Options.main.swapAirAttacks && player.zeroAirSpecialWeapon.type == 0)
			) {
				if (player.zeroAirSpecialWeapon.type == 0) {
					doZeroGenericAttack("attack_air2", "saber1"); return;
				}
				player.zeroAirSpecialWeapon.attack(this); return;
			}
			doZeroGenericAttack(charState.attackSprite, "saber1"); return;
		}
	}

	// ----------------------------------------------------------------------
	// Generic attack code
	// ----------------------------------------------------------------------
	public void doZeroGenericAttack(string attackSprite, string attackSound) {
		turnToInput(player.input, player);
		if (player.hasKnuckle()) {
			attackSprite = attackSprite.Replace("attack", "punch");
			if (charState is Jump || charState is Fall || charState is WallKick) {
				attackSprite = "kick_air";
			}
		}
		if (Global.spriteNames.Contains(getSprite(attackSprite))) {
			changeSprite(getSprite(attackSprite), true);
			playSound(attackSound, forcePlay: false, sendRpc: true);
		}
	}
}
