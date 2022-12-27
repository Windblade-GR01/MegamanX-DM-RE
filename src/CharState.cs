using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class CharState
{
	public string sprite;

	public string defaultSprite;

	public string attackSprite;

	public string shootSprite;

	public string transitionSprite;

	public string landSprite;

	public Point busterOffset;

	public Character character;

	public Collider lastLeftWallCollider;

	public Collider lastRightWallCollider;

	public Wall lastLeftWall;

	public Wall lastRightWall;

	public float stateTime;

	public string enterSound;

	public float framesJumpNotHeld;

	public bool isGrabbing;

	public bool invincible;

	public bool superArmor;

	public bool immuneToWind;

	public int accuracy;

	private float lastJumpPressedTime;

	public Player player => character.player;

	public CharState(string sprite, string shootSprite = null, string attackSprite = null, string transitionSprite = null)
	{
		init(sprite, shootSprite, attackSprite, transitionSprite);
	}

	public void init(string sprite, string shootSprite = null, string attackSprite = null, string transitionSprite = null) {
		this.sprite = (string.IsNullOrEmpty(transitionSprite) ? sprite : transitionSprite);
		this.transitionSprite = transitionSprite;
		defaultSprite = sprite;
		this.shootSprite = shootSprite;
		this.attackSprite = attackSprite;
		stateTime = 0f;
	}

	public bool canShoot()
	{
		if (!string.IsNullOrEmpty(shootSprite))
		{
			return character.canShoot();
		}
		return false;
	}

	public bool canAttack()
	{
		if (!string.IsNullOrEmpty(attackSprite) && !character.isInvulnerableAttack())
		{
			return character.saberCooldown == 0f;
		}
		return false;
	}

	public virtual void onExit(CharState newState)
	{
		if (!(newState is Jump) && !(newState is Fall) && !(newState is WallKick) && !(newState is Dash) && !(newState is X2ChargeShot) && !(newState is VulcanCharState) && !(newState is StrikeChainPullToWall) && !(newState is SigmaSlashState) && !(newState is SigmaClawState) && !(newState is SigmaWallDashState) && !(newState is X6SaberState))
		{
			if (character.isDashing && newState is AirDash)
			{
				character.dashedInAir++;
			}
			if (character.isDashing && newState is UpDash)
			{
				character.dashedInAir++;
			}
			character.isDashing = false;
		}
		if (newState is Hurt || newState is Die || newState is Frozen || newState is Crystalized || newState is Stunned)
		{
			character.strikeChainProj?.destroySelf();
			if (!(newState is Hurt hurtState) || !hurtState.isMiniFlinch())
			{
				character.beeSwarm?.destroy();
			}
		}
		if (!(newState is Idle) && !(newState is Run) && !(newState is Crouch) && !(newState is Taunt) && !(newState is GigaCrushCharState) && !(newState is XSaberState) && !(newState is X6SaberState) && !(newState is X2ChargeShot) && !(newState is X3ChargeShot) && !(newState is GravityWellChargedState) && !(newState is RaySplasherChargedState) && !(newState is TriadThunderChargedState))
		{
			character.iceSled = null;
		}
		if (string.IsNullOrEmpty(newState?.shootSprite))
		{
			character.setShootRaySplasher(isShooting: false);
		}
		if (character.isZooming())
		{
			character.zoomOut();
		}
		if (invincible)
		{
			player.delaySubtank();
		}
	}

	public virtual void onEnter(CharState oldState)
	{
		if (!string.IsNullOrEmpty(enterSound))
		{
			character.playSound(enterSound, forcePlay: false, sendRpc: true);
		}
	}

	public virtual bool canEnter(Character character)
	{
		if (character.charState is InRideArmor && !(this is Die) && !(this is Idle) && !(this is Jump) && !(this is Fall) && !(this is StrikeChainHooked) && !(this is ParasiteCarry) && !(this is Grabbed) && !(this is NecroBurstAttack) && !(this is UPGrabbed) && !(this is WhirlpoolGrabbed) && !(this is DeadLiftGrabbed))
		{
			return false;
		}
		if (character.player.isViralSigma())
		{
			if (!(this is ViralSigmaBeamState) && !(this is ViralSigmaIdle) && !(this is ViralSigmaTaunt) && !(this is ViralSigmaShoot) && !(this is ViralSigmaTackle) && !(this is ViralSigmaPossessStart) && !(this is ViralSigmaPossess))
			{
				return this is Die;
			}
			return true;
		}
		if (character.charState is WarpOut && !(this is WarpIn))
		{
			return false;
		}
		return true;
	}

	public virtual bool canExit(Character character, CharState newState)
	{
		if (character.charState is Die && !(newState is VileRevive)
			&& !(newState is WolfSigmaRevive) && !(newState is XReviveStart)
			&& !(newState is ViralSigmaRevive) && !(newState is ResistDeathVile)
		){
			return false;
		}
		return true;
	}

	public bool inTransition()
	{
		if (!string.IsNullOrEmpty(transitionSprite) && sprite == transitionSprite && character?.sprite?.name != null)
		{
			return character.sprite.name.Contains(transitionSprite);
		}
		return false;
	}

	public virtual void render(float x, float y)
	{
	}

	public CollideData getHitWall(Character character, float x, float y)
	{
		List<CollideData> hits = Global.level.checkCollisionsActor(character, x, y);
		CollideData bestWall = hits.FirstOrDefault((CollideData h) => h.gameObject is Wall wall && !wall.collider.isClimbable);
		if (bestWall != null)
		{
			return bestWall;
		}
		return hits.FirstOrDefault();
	}

	public virtual void update()
	{
		if (inTransition())
		{
			character.frameSpeed = 1f;
			if (character.isAnimOver() && !Global.level.gameMode.isOver)
			{
				sprite = defaultSprite;
				character.changeSpriteFromName(sprite, resetFrame: true);
			}
		}
		stateTime += Global.spf;
		CollideData lastLeftWallData = getHitWall(character, (0f - Global.spf) * 60f, 0f);
		lastLeftWallCollider = lastLeftWallData?.collider;
		if (lastLeftWallCollider != null && !lastLeftWallCollider.isClimbable)
		{
			lastLeftWallCollider = null;
		}
		lastLeftWall = lastLeftWallData?.gameObject as Wall;
		CollideData lastRightWallData = getHitWall(character, Global.spf * 60f, 0f);
		lastRightWallCollider = lastRightWallData?.collider;
		if (lastRightWallCollider != null && !lastRightWallCollider.isClimbable)
		{
			lastRightWallCollider = null;
		}
		lastRightWall = lastRightWallData?.gameObject as Wall;
		if (Global.level.movingPlatforms.Count > 0)
		{
			CollideData leftWallPlat = getHitWall(character, (0f - Global.spf) * 300f, 0f);
			if (leftWallPlat?.gameObject is Wall)
			{
				Wall wall2 = leftWallPlat.gameObject as Wall;
				if (wall2.isMoving)
				{
					character.move(wall2.deltaMove);
					lastLeftWallCollider = wall2.collider;
				}
			}
			CollideData rightWallPlat = getHitWall(character, Global.spf * 300f, 0f);
			if (rightWallPlat?.gameObject is Wall)
			{
				Wall wall = rightWallPlat.gameObject as Wall;
				if (wall.isMoving)
				{
					character.move(wall.deltaMove);
					lastRightWallCollider = wall.collider;
				}
			}
		}
		if (character.grounded && !string.IsNullOrEmpty(landSprite) && sprite != landSprite)
		{
			sprite = landSprite;
			int oldFrameIndex = character.sprite.frameIndex;
			float oldFrameTime = character.sprite.frameTime;
			character.changeSpriteFromName(sprite, resetFrame: false);
			character.sprite.frameIndex = oldFrameIndex;
			character.sprite.frameTime = oldFrameTime;
		}

		if (player.isX) {
			bool usedQCF = player.input.checkQCF(player, player.character.xDir, "shoot"); ;
			bool usedDP = player.input.checkDragonPunch(player, player.character.xDir, "shoot"); ;

			if (character.charState is MegaCrushCharState
				|| character.charState is GigaCrushCharState
				|| character.charState is NovaStrikeState
				|| character.charState is Hadouken
				|| character.charState is Shoryuken
				|| character.player.health <= 0
			) {
				return;
			}

			if (character.grounded) {
				if (usedQCF && character.hadoukenCooldownTime == 0f
					&& player.hasAllArmor(ArmorId.Xtreme) && !character.isInvisibleBS.getValue()
				) {
					character.changeState(new GadokenState(), true);
				}
				if (player.isX && character.hasHadoukenEquipped() && character.canUseFgMove() && usedQCF) {
					character.fgMoveAmmo -= 8f;
					if (character.fgMoveAmmo < 0) { character.fgMoveAmmo = 0; }
					character.changeState(new Hadouken(), forceChange: true);
				}
				else if (player.isX && character.hasShoryukenEquipped() && character.canUseFgMove() && usedDP) {
					character.fgMove2Ammo -= 8f;
					if (character.fgMove2Ammo < 0) { character.fgMove2Ammo = 0; }
					character.changeState(new Shoryuken(character.isUnderwater()), forceChange: true);
				}
			} else {
				if (usedDP && character.shoryukenCooldownTime == 0f
				&& player.hasAllArmor(ArmorId.Xtreme) && !character.isInvisibleBS.getValue()
				) {
					character.changeState(new KoryukenState(), true);
				}
				else if (usedQCF && character.hadoukenCooldownTime == 0f
				&& player.hasAllArmor(ArmorId.Xtreme) && !character.isInvisibleBS.getValue()
				) {
					character.changeState(new GadokenState(), true);
				}
				if (player.isX && character.hasShoryukenEquipped() && character.canUseFgMove() && usedDP) {
					character.fgMove2Ammo -= 8f;
					if (character.fgMove2Ammo < 0) { character.fgMove2Ammo = 0; }
					character.changeState(new Shoryuken(character.isUnderwater()), forceChange: true);
				}
			}
		}
	}

	public void airCode()
	{
		if (character.grounded)
		{
			character.playSound("land", forcePlay: false, sendRpc: true);
			string ts = "land";
			if (character.sprite != null && character.sprite.name.EndsWith(shootSprite))
			{
				ts = "";
			}
			if (character.sprite.name.Contains("hyouretsuzan"))
			{
				ts = "hyouretsuzan_land";
				if (!character.sprite.name.Contains("_start") || character.frameIndex > 0)
				{
					character.breakFreeze(player, character.pos.addxy(character.xDir * 5, 0f), sendRpc: true);
				}
			}
			if (character.sprite.name.Contains("rakukojin"))
			{
				ts = "rakukojin_land";
				if (!character.sprite.name.Contains("_start") || character.frameIndex > 0)
				{
					character.playSound("swordthud", forcePlay: false, sendRpc: true);
				}
			}
			if (character.sprite.name.Contains("quakeblazer") && character.charState is Hyouretsuzan h)
			{
				ts = "quakeblazer_land";
				h.quakeBlazerExplode(hitGround: true);
			}
			if (character.sprite.name.Contains("dropkick") && character.charState is DropKickState)
			{
				ts = "dropkick_land";
			}
			//character.player.vileBallWeapon.shootTime = 0f;
			character.quakeBlazerBounces = 0;
			character.dashedInAir = 0;
			changeToIdle(ts);
			if (character.ai != null)
			{
				character.ai.jumpTime = 0f;
			}
			return;
		}
		if (character.vel.y * character.getYMod() < 0f && Global.level.checkCollisionActor(character, 0f, -1f) != null)
		{
			if (character.gravityWellModifier < 0f && character.vel.y * character.getYMod() < -300f)
			{
				Damager.applyDamage(character.lastGravityWellDamager, 4f, 0.5f, 13, character, weakness: false, 22, 45, character, 66);
			}
			character.vel.y = 0f;
			if (this is Hyouretsuzan || this is DropKickState)
			{
				character.changeState(new Fall(), forceChange: true);
			}
		}
		if (this is Hyouretsuzan || this is DropKickState || this is SigmaUpDownSlashState)
		{
			return;
		}
		if (player.dashPressed(out var dashControl) && character.canAirDash() && character.canDash())
		{
			CharState dashState = ((!player.input.isHeld("up", player) || !player.isX || !player.hasBootsArmor(3)) ? ((CharState)new AirDash(dashControl)) : ((CharState)new UpDash("dash")));
			if (!character.isDashing)
			{
				character.changeState(dashState);
				return;
			}
			if (character.player.isX && (character.player.hasChip(0) || !(dashState is AirDash) || !character.lastAirDashWasSide) && (character.player.hasChip(0) || !(dashState is AirDash) || !character.isDashing) && (character.player.hasChip(0) || !(dashState is UpDash) || character.lastAirDashWasSide) && character.player.hasChip(0))
			{
				character.changeState(dashState);
				return;
			}
		}
		if (player.input.isPressed("jump", player) && character.canJump())
		{
			lastJumpPressedTime = Global.time;
		}
		if (player.isZero && Global.time - lastJumpPressedTime < 0.1f && !character.isDashing && character.canAirDash() && character.wallKickCooldown == 0f && character.flag == null && !character.sprite.name.Contains("kick_air"))
		{
			character.dashedInAir++;
			character.vel.y = 0f - character.getJumpPower();
			character.changeState(new Jump());
			return;
		}
		if (player.isX && player.input.isPressed("jump", player) && character.canJump() && character.isUnderwater() && character.chargedBubbles.Count > 0 && character.flag == null)
		{
			character.vel.y = 0f - character.getJumpPower();
			character.changeState(new Jump());
			return;
		}
		if (player.isAxl && !player.isAI && player.input.isPressed("jump", player) && character.canJump() && !character.isDashing && character.canAirDash() && character.flag == null)
		{
			character.dashedInAir++;
			character.changeState(new Hover(), forceChange: true);
		}
		if (player.isX && !player.isAI && player.hasUltimateArmor() && player.input.isPressed("jump", player) && character.canJump() && !character.isDashing && character.canAirDash())
		{
			character.dashedInAir++;
			character.changeState(new XHover(), forceChange: true);
		}
		if (character.gravityWellModifier > 0f)
		{
			if (!player.input.isHeld("jump", player) && character.vel.y * character.getYMod() < 0f)
			{
				framesJumpNotHeld += 1f;
				if (framesJumpNotHeld > 3f)
				{
					framesJumpNotHeld = 0f;
					character.vel.y = 0f;
				}
			}
			if (player.input.isHeld("jump", player))
			{
				framesJumpNotHeld = 0f;
			}
		}
		checkLadder(isGround: false);
		Point move = new Point(0f, 0f);
		WallKick wallKick = this as WallKick;
		if (player.input.isHeld("left", player))
		{
			if (wallKick == null || wallKick.kickSpeed <= 0f)
			{
				if (player.character.canMove())
				{
					move.x = (0f - character.getRunSpeed()) * character.getDashSpeed();
				}
				if (player.character.canTurn())
				{
					character.xDir = -1;
				}
			}
		}
		else if (player.input.isHeld("right", player) && (wallKick == null || wallKick.kickSpeed >= 0f))
		{
			if (player.character.canMove())
			{
				move.x = character.getRunSpeed() * character.getDashSpeed();
			}
			if (player.character.canTurn())
			{
				character.xDir = 1;
			}
		}
		if (move.magnitude > 0f)
		{
			character.move(move);
		}
		if (!character.canClimb())
		{
			return;
		}
		if ((player.input.isPressed("left", player) && !player.isAI) || (player.input.isHeld("left", player) && (character.vel.y * character.getYMod() > 0f || lastLeftWallCollider == null)))
		{
			if (lastLeftWallCollider != null)
			{
				player.character.changeState(new WallSlide(-1, lastLeftWall));
			}
		}
		else if (((player.input.isPressed("right", player) && !player.isAI) || (player.input.isHeld("right", player) && (character.vel.y * character.getYMod() > 0f || lastRightWallCollider == null))) && lastRightWallCollider != null)
		{
			player.character.changeState(new WallSlide(1, lastRightWall));
		}
	}

	public void groundCode()
	{
		if (!character.grounded)
		{
			character.changeState(new Fall());
		}
		else
		{
			if (character.isAttacking())
			{
				return;
			}
			else if (player.input.isPressed("jump", player) && character.canJump())
			{
				bool hasIceSled = character.iceSled != null;
				character.vel.y = -character.getJumpPower();
				character.changeState(new Jump(), hasIceSled);
			}
			else if (player.isZero && !character.isDashing && !player.hasKnuckle() && (player.input.isHeld("weaponleft", player) || player.input.isHeld("weaponright", player)) && (!player.isDisguisedAxl || player.input.isHeld("down", player)))
			{
				character.changeState(new SwordBlock());
			}
			else if (player.input.isPressed("down", player) && character.canClimb()
				&& !character.reversedGravity && this is not HyorogaStartState
			) {
				character.checkLadderDown = true;
				List<CollideData> ladders = Global.level.getTriggerList(character, 0f, 1f, null, typeof(Ladder));
				if (ladders.Count > 0)
				{
					Rect rect = ladders[0].collider.shape.getRect();
					float xDist = (rect.x1 + rect.x2) / 2f - character.pos.x;
					if (MathF.Abs(xDist) < 10f && Global.level.checkCollisionActor(character, xDist, 30f) == null)
					{
						float midX = ladders[0].collider.shape.getRect().center().x;
						character.changeState(new LadderClimb(ladders[0].gameObject as Ladder, midX));
						character.move(new Point(0f, 30f), useDeltaTime: false);
						character.stopCamUpdate = true;
					}
				}
				character.checkLadderDown = false;
			}
			else if (player.isCrouchHeld() && !character.isDashing && !character.reversedGravity)
			{
				if (!player.isSigma)
				{
					character.changeState(new Crouch());
				}
				else if (!character.isAttacking() && character.noBlockTime == 0f)
				{
					character.changeState(new SwordBlock());
				}
			}
			else if (player.input.isPressed("taunt", player) && !character.isAnyZoom() && character.sniperMissileProj == null)
			{
				character.changeState(new Taunt());
			}
			else if (character.canClimb() && !character.reversedGravity && this is not HyorogaStartState)
			{
				checkLadder(isGround: true);
			}
		}
	}

	public void groundCodeWithMove()
	{
		groundCode();
		if (player.character.canTurn() && (player.input.isHeld("left", player) || player.input.isHeld("right", player)))
		{
			if (player.input.isHeld("left", player))
			{
				character.xDir = -1;
			}
			if (player.input.isHeld("right", player))
			{
				character.xDir = 1;
			}
			if (player.character.canMove())
			{
				character.changeState(new Run());
			}
		}
	}

	public void changeToIdle(string ts = "")
	{
		if (string.IsNullOrEmpty(ts) && (player.input.isHeld("left", player) || player.input.isHeld("right", player)))
		{
			character.changeState(new Run());
		}
		else
		{
			character.changeState(new Idle(ts));
		}
	}

	public void checkLadder(bool isGround)
	{
		if (!player.input.isHeld("up", player))
		{
			return;
		}
		List<CollideData> ladders = Global.level.getTriggerList(character, 0f, 0f, null, typeof(Ladder));
		if (ladders.Count <= 0)
		{
			return;
		}
		float midX = ladders[0].collider.shape.getRect().center().x;
		if (!(Math.Abs(character.pos.x - midX) < 12f))
		{
			return;
		}
		Rect rect = ladders[0].collider.shape.getRect();
		float snapX = (rect.x1 + rect.x2) / 2f;
		if (Global.level.checkCollisionActor(character, snapX - character.pos.x, 0f) == null)
		{
			float? incY = null;
			if (isGround)
			{
				incY = -10f;
			}
			character.changeState(new LadderClimb(ladders[0].gameObject as Ladder, midX, incY));
		}
	}

	public void clampViralSigmaPos()
	{
		float w = 25f;
		float h = 35f;
		if (character.pos.y < h)
		{
			Point lerpPos3 = Point.lerp(b: new Point(character.pos.x, h), a: character.pos, t: Global.spf * 10f);
			character.changePos(lerpPos3);
		}
		if (character.pos.x < w)
		{
			Point lerpPos2 = Point.lerp(b: new Point(w, character.pos.y), a: character.pos, t: Global.spf * 10f);
			character.changePos(lerpPos2);
		}
		float rightBounds = (float)Global.level.width - w;
		if (character.pos.x > rightBounds)
		{
			Point lerpPos = Point.lerp(b: new Point(rightBounds, character.pos.y), a: character.pos, t: Global.spf * 10f);
			character.changePos(lerpPos);
		}
	}
}
