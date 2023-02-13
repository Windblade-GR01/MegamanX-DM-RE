namespace MMXOnline;

public class KaiserSigmaBaseState : CharState
{
	public bool canShootBallistics;

	public bool showExhaust;

	public int exhaustMoveDir;

	public KaiserSigmaBaseState(string sprite)
		: base(sprite)
	{
		immuneToWind = true;
	}

	public override void update()
	{
		base.update();
		character.stopMoving();
		if (!(this is KaiserSigmaHoverState) && !(this is KaiserSigmaFallState) && character.kaiserHoverCooldown == 0f)
		{
			Helpers.decrementTime(ref character.kaiserHoverTime);
		}
		Helpers.decrementTime(ref character.kaiserMissileShootTime);
		Helpers.decrementTime(ref character.kaiserLeftMineShootTime);
		Helpers.decrementTime(ref character.kaiserRightMineShootTime);
		Helpers.decrementTime(ref character.kaiserHoverCooldown);
		if (!isKaiserSigmaTouchingGround() && (character.charState is KaiserSigmaIdleState || character.charState is KaiserSigmaBeamState))
		{
			character.changeState(new KaiserSigmaHoverState(), forceChange: true);
		}
		if (Global.level.gameMode.isOver && Global.level.gameMode.playerWon(base.player) && !character.kaiserWinTauntOnce && character.charState is KaiserSigmaIdleState)
		{
			character.kaiserWinTauntOnce = true;
			character.changeState(new KaiserSigmaTauntState(), forceChange: true);
		}
		if (showExhaust)
		{
			character.kaiserExhaustL.visible = true;
			character.kaiserExhaustR.visible = true;
			character.kaiserExhaustL.changePos(character.getFirstPOIOrDefault("exhaustL"));
			character.kaiserExhaustR.changePos(character.getFirstPOIOrDefault("exhaustR"));
			if (exhaustMoveDir != 0)
			{
				character.kaiserExhaustL.changeSpriteIfDifferent("sigma3_kaiser_exhaust2", resetFrame: true);
				character.kaiserExhaustR.changeSpriteIfDifferent("sigma3_kaiser_exhaust2", resetFrame: true);
				character.kaiserExhaustL.xDir = -exhaustMoveDir;
				character.kaiserExhaustR.xDir = -exhaustMoveDir;
			}
			else
			{
				character.kaiserExhaustL.changeSpriteIfDifferent("sigma3_kaiser_exhaust", resetFrame: true);
				character.kaiserExhaustR.changeSpriteIfDifferent("sigma3_kaiser_exhaust", resetFrame: true);
			}
		}
		else
		{
			character.kaiserExhaustL.visible = false;
			character.kaiserExhaustR.visible = false;
		}
		if (canShootBallistics)
		{
			ballisticAttackLogic();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public void tauntLogic()
	{
		if (!Global.level.gameMode.isOver && base.player.input.isPressed("taunt", base.player))
		{
			character.changeState(new ViralSigmaTaunt(isWin: false), forceChange: true);
		}
	}

	public bool isKaiserSigmaTouchingGround()
	{
		return character.checkCollision(0f, 5f) != null;
	}

	public void ballisticAttackLogic()
	{
		bool weaponL = base.player.input.isPressed("weaponleft", base.player);
		bool weaponR = base.player.input.isPressed("weaponright", base.player);
		if (base.player.input.isPressed("special1", base.player) && character.isKaiserSigmaGrounded())
		{
			if (character.kaiserMissileShootTime == 0f)
			{
				character.kaiserMissileShootTime = 2f;
				Point posL = character.getFirstPOIOrDefault("missileL");
				Point posR = character.getFirstPOIOrDefault("missileR");
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new KaiserSigmaMissileProj(new KaiserMissileWeapon(), posL.addxy(-8 * character.xDir, 0f), base.player, base.player.getNextActorNetId(), rpc: true);
				}, 0f));
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new KaiserSigmaMissileProj(new KaiserMissileWeapon(), posL, base.player, base.player.getNextActorNetId(), rpc: true);
				}, 0.15f));
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new KaiserSigmaMissileProj(new KaiserMissileWeapon(), posR, base.player, base.player.getNextActorNetId(), rpc: true);
				}, 0.3f));
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new KaiserSigmaMissileProj(new KaiserMissileWeapon(), posR.addxy(8 * character.xDir, 0f), base.player, base.player.getNextActorNetId(), rpc: true);
				}, 0.45f));
			}
		}
		else
		{
			if (!(weaponL || weaponR))
			{
				return;
			}
			if ((weaponR && character.xDir == 1) || (weaponL && character.xDir == -1))
			{
				if (character.kaiserRightMineShootTime == 0f)
				{
					character.kaiserRightMineShootTime = 1f;
					if (character.rightMineMod % 2 == 0)
					{
						new KaiserSigmaMineProj(new KaiserMineWeapon(), character.getFirstPOIOrDefault("mineR1"), character.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
					}
					else
					{
						new KaiserSigmaMineProj(new KaiserMineWeapon(), character.getFirstPOIOrDefault("mineR2"), character.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
					}
					character.rightMineMod++;
				}
			}
			else if (((weaponR && character.xDir == -1) || (weaponL && character.xDir == 1)) && character.kaiserRightMineShootTime == 0f)
			{
				character.kaiserRightMineShootTime = 1f;
				if (character.leftMineMod % 2 == 0)
				{
					new KaiserSigmaMineProj(new KaiserMineWeapon(), character.getFirstPOIOrDefault("mineL1"), -character.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
				}
				else
				{
					new KaiserSigmaMineProj(new KaiserMineWeapon(), character.getFirstPOIOrDefault("mineL2"), -character.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
				}
				character.leftMineMod++;
			}
		}
	}
}
