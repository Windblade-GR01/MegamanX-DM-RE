namespace MMXOnline;

public partial class Character : Actor, IDamagable {

	public void updateZeroGroundCommands() {
		// Some checks used for animation canceling.
		bool canCancel = sprite.name == "zero_attack2" && framePercent > 0.55f
			|| sprite.name == "zero_punch" && framePercent > 0.4f;
		bool canCancel1 = (sprite.name == "zero_attack" && framePercent > 0.65f);
		int yDirPressed = 0;
		if (player.input.isHeld("up", player)) {
			yDirPressed--;
		}
		if (player.input.isHeld("down", player)) {
			yDirPressed++;
		}
		bool spcPressed = player.input.isPressed("special1", player);
		bool attackPressed = player.input.isPressed("shoot", player);
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;
		if (reversedGravity) {
			yDirPressed *= -1;
		}

		// ----------------------------------------
		// Commands are checked here.
		// ----------------------------------------

		// ----------------------------------------------------------------------
		// Up commands.
		if (yDirPressed == -1 && ryuenjinCooldown <= 0f) {
			if ((spcPressed || lenientAttackPressed) && (!isAttacking() || canCancel)) {
				turnToInput(player.input, player);
				changeState(
					new Ryuenjin(
						lenientAttackPressed ? player.zeroUppercutWeaponA : player.zeroUppercutWeaponS,
						isUnderwater()
					),
					forceChange: true
				);
				return;
			}
		}

		// ----------------------------------------------------------------------
		// Down commands.
		if (yDirPressed == 1) {
			if (spcPressed
				&& (!isAttacking() || canCancel || canCancel1)
				&& rakuhouhaCooldown <= 0
				&& player.zeroGigaAttackWeapon.ammo >= player.zeroGigaAttackWeapon.getAmmoUsage(0)
			) {
				turnToInput(player.input, player);
				player.zeroGigaAttackWeapon.addAmmo(0f - player.zeroGigaAttackWeapon.getAmmoUsage(0), player);
				if (player.zeroGigaAttackWeapon is RekkohaWeapon) {
					changeState(new Rekkoha(player.zeroGigaAttackWeapon), forceChange: true); return;
				} else {
					changeState(new Rakuhouha(player.zeroGigaAttackWeapon), forceChange: true); return;
				}
			}
			if (attackPressed && !isAttacking() || lenientAttackPressed && canCancel) {
				if (!player.hasKnuckle()) {
					if (charState is not Dash) {
						if (isAttacking()) {
							doZeroGenericAttack("attack_crouch", "saber3"); return;
						}
						doZeroGenericAttack("attack_crouch", "saber1"); return;
					}
				}
			}
		}


		// ----------------------------------------------------------------------
		// Normal commands.
		if (spcPressed) {
			if (reversedGravity && hyorogaCooldown <= 0 && !isAttacking()) {
				hyorogaCooldown = 1.25f;
				turnToInput(player.input, player);
				changeState(new HyorogaState(), true); return;
			} else if (!reversedGravity) {
				if (charState is Dash) {
					turnToInput(player.input, player);
					slideVel = (float)xDir * getDashSpeed() * getRunSpeed();
					player.raijingekiWeapon.attack(this); return;
				}
				if (!isAttacking()) {
					turnToInput(player.input, player);
					player.raijingekiWeapon.attack(this); return;
				} else if (canCancel || canCancel1) {
					turnToInput(player.input, player);
					player.raijingekiWeapon.attack2(this); return;
				}
			}
		}
		if (attackPressed && charState.attackSprite != "" && !isAttacking()) {
			if (stockedXSaber >= 1 && xSaberCooldown == 0f) {
				xSaberCooldown = 1f;
				turnToInput(player.input, player);
				stockSaber(stockOrUnstock: false);
				changeState(new ZSaberProjSwingState(grounded, true, true), forceChange: true);
				return;
			}
			if (player.hasKnuckle()) {
				doZeroGenericAttack(charState.attackSprite, "punch1"); return;
			}
			if (charState is Dash && dashAttackCooldown <= 0f) {
				doZeroGenericAttack("attack_dash2", "saber3"); return;
			}
			doZeroGenericAttack(charState.attackSprite, "saber1"); return;
		} else if (lenientAttackPressed
			&& (canCancel || canCancel1
			|| (sprite.name == "zero_punch2" && isAwakenedGenmuZero() && framePercent > 0.6f)
		)) {
			if (sprite.name == "zero_attack") {
				doZeroGenericAttack("attack2", "saber2"); return;
			} else if (sprite.name == "zero_attack2" || (sprite.name == "zero_punch2" && isAwakenedZero())) {
				if (isAwakenedZero()) {
					turnToInput(player.input, player);
					if (isAwakenedGenmuZero()) {
						changeState(new GenmuState(), forceChange: true);
						return;
					}
					changeState(new ZSaberProjSwingState(grounded, true, player.hasKnuckle()), forceChange: true); return;
				}
				doZeroGenericAttack("attack3", "saber3"); return;
			}
			if (player.hasKnuckle()) {
				doZeroGenericAttack("punch2", "punch2"); return;
			}
		}
	}

	// ----------------------------------------------------------------------
	// Generic attack code
	// ----------------------------------------------------------------------
	public void doZeroGenericAttack(string attackSprite, string attackSound) {
		turnToInput(player.input, player);

		if (player.hasKnuckle()) {
			if (charState is Crouch) {
				changeState(new Idle(), forceChange: true);
				attackSprite = charState.attackSprite;
			}
			attackSprite = attackSprite.Replace("attack", "punch");
			if (charState is Jump || charState is Fall || charState is WallKick) {
				attackSprite = "kick_air";
			}
		}

		if (charState is Run) {
			changeState(new Idle(), forceChange: true);
		} else if (charState is Dash) {
			if (dashAttackCooldown <= 0f) {
				if (player.hasKnuckle()) {
					changeState(new ZeroSpinKickState(), forceChange: true); return;
				}
				dashAttackCooldown = maxDashAttackCooldown;
				slideVel = (float)xDir * getDashSpeed() * getRunSpeed();
				changeState(new Idle(), forceChange: true);
			} else {
				changeState(new Idle(), forceChange: true);
				attackSprite = charState.attackSprite;
			}
		}
		if (Global.spriteNames.Contains(getSprite(attackSprite))) {
			changeSprite(getSprite(attackSprite), true);
			playSound(attackSound, forcePlay: false, sendRpc: true);
		}
	}

	// ----------------------------------------------------------------------
	// Air attacks;
	public void updateZeroAirCommands() {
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
		bool spcPressed = player.input.isPressed("special1", player);
		bool attackPressed = player.input.isPressed("shoot", player);
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;
		bool canCancel = (sprite.name == "zero_attack_air" && sprite.frameIndex > 6)
		|| (sprite.name == "zero_attack_air2" && sprite.frameIndex > 0);

		// ----------------------------------------------------------------------
		if (yDirPressed == -1 && ryuenjinCooldown <= 0f && canAirDash()
			&& (lenientAttackPressed || spcPressed)
			&& (!isAttacking() || canCancel)
		) {
			int attackPicked = 0;
			if (player.zeroUppercutWeaponA.type == (int)RyuenjinType.Rising && attackPressed && !isAttacking()) {
				attackPicked = 1;
			} else if (player.zeroUppercutWeaponS.type == (int)RyuenjinType.Rising && spcPressed && !isAttacking()) {
				attackPicked = 2;
			}
			if (attackPicked != 0 && !isAttacking()) {
				changeState(
					new Ryuenjin(
						attackPicked == 1 ? player.zeroUppercutWeaponA : player.zeroUppercutWeaponS,
						isUnderwater()
					),
					forceChange: true
				);
				return;
			}
		}

		// ----------------------------------------------------------------------
		if (yDirPressed == 1 && hyouretsuzanCooldown <= 0f
			&& (lenientAttackPressed || spcPressed)
			&& (!isAttacking() || canCancel)
		) {
			if (!player.hasKnuckle()) {
				changeState(
					new Hyouretsuzan(
						lenientAttackPressed ? player.zeroDownThrustWeaponA : player.zeroDownThrustWeaponS
					),
					forceChange: true
				);
			} else {
				changeState(new DropKickState(), forceChange: true);
			}
		}

		// ----------------------------------------------------------------------
		if ((attackPressed || spcPressed) && charState.attackSprite != "" && !isAttacking()) {
			if (stockedXSaber >= 1 && xSaberCooldown == 0f) {
				xSaberCooldown = 1f;
				stockSaber(stockOrUnstock: false);
				changeState(new ZSaberProjSwingState(grounded, true, true), forceChange: true);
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
}