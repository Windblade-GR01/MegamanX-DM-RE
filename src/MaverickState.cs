using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MaverickState
{
	public string sprite;

	public string defaultSprite;

	public string transitionSprite;

	// For air-ground transitions.
	public string jumpSprite = null;
	public string landSprite = null;
	public bool landJumpFrameReset = true;
	public bool wasGrounded;
	public bool releasedJumpOnce;
	public bool usesDefaultLand = false;
	public bool canStompLand = true;

	public float stateTime;

	public int stateFrame;

	public float framesJumpNotHeld;

	public float flySoundTime;

	public bool once;

	public string enterSound;

	public bool stopMoving;

	public bool canEnterSelf = true;

	public bool useGravity = true;

	public bool superArmor;

	public float consecutiveWaitTime;

	public bool stopMovingOnEnter;

	public bool exitOnAnimEnd;

	public bool wasFlying;

	public Collider lastLeftWallCollider;

	public Collider lastRightWallCollider;
 
	public Wall lastLeftWall;

	public Wall lastRightWall;

	public Maverick maverick;

	public MaverickStateConsecutiveData consecutiveData;

	public int jumpFramesHeld;

	public const int maxJumpFrames = 10;

	public bool hitLadder;

	public float shootHeldTime;

	public Player player => maverick?.player;

	public Input input => maverick?.input;

	public bool isAI => maverick.aiBehavior != MaverickAIBehavior.Control;

	public bool canLandCustom = false;

	public bool? triggerAiCooldown = null;

	public bool canAiAttack = false;

	public bool canActGround = false;

	public bool canActAir = false;

	public MaverickState(string sprite, string transitionSprite = null)
	{
		this.sprite = (string.IsNullOrEmpty(transitionSprite) ? sprite : transitionSprite);
		this.transitionSprite = transitionSprite;
		defaultSprite = sprite;
		stateTime = 0f;
	}

	public virtual void update() {
		inAttackLandingCode();

		if (inTransition()) {
			maverick.frameSpeed = 1f;
			if (maverick.isAnimOver() && !Global.level.gameMode.isOver) {
				sprite = defaultSprite;
				maverick.changeSpriteFromName(sprite, resetFrame: true);
			}
		} else {
			if (wasGrounded) {
				if (!maverick.grounded) {
					maverick.changeSpriteFromName(jumpSprite, landJumpFrameReset);
				}
			}
			else {
				if (maverick.grounded) {
					maverick.changeSpriteFromName(landSprite, landJumpFrameReset);
				}
			}
		}
		stateTime += Global.spf;
		stateFrame++;
		CollideData lastLeftWallData = maverick.getHitWall((0f - Global.spf) * 60f, 0f);
		lastLeftWallCollider = lastLeftWallData?.otherCollider;
		if (lastLeftWallCollider != null && !lastLeftWallCollider.isClimbable)
		{
			lastLeftWallCollider = null;
		}
		lastLeftWall = lastLeftWallData?.gameObject as Wall;
		CollideData lastRightWallData = maverick.getHitWall(Global.spf * 60f, 0f);
		lastRightWallCollider = lastRightWallData?.otherCollider;
		if (lastRightWallCollider != null && !lastRightWallCollider.isClimbable)
		{
			lastRightWallCollider = null;
		}
		lastRightWall = lastRightWallData?.gameObject as Wall;
		CollideData leftWallPlat = maverick.getHitWall((0f - Global.spf) * 300f, 0f);
		if (leftWallPlat?.gameObject is Wall leftWall && leftWall.isMoving)
		{
			maverick.move(leftWall.deltaMove);
			lastLeftWallCollider = leftWall.collider;
		}
		else if (leftWallPlat?.gameObject is Actor leftActor && leftActor.isPlatform && leftActor.pos.x < maverick.pos.x)
		{
			lastLeftWallCollider = leftActor.collider;
		}
		CollideData rightWallPlat = maverick.getHitWall(Global.spf * 300f, 0f);
		if (rightWallPlat?.gameObject is Wall rightWall && rightWall.isMoving)
		{
			maverick.move(rightWall.deltaMove);
			lastRightWallCollider = rightWall.collider;
		}
		else if (rightWallPlat?.gameObject is Actor rightActor && rightActor.isPlatform && rightActor.pos.x > maverick.pos.x)
		{
			lastRightWallCollider = rightActor.collider;
		}
		if (exitOnAnimEnd && maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
		wasGrounded = maverick.grounded;
	}

	public virtual bool canEnter(Maverick maverick)
	{
		if (!canEnterSelf && maverick.state.GetType() == GetType())
		{
			return false;
		}
		return true;
	}

	public virtual void onEnter(MaverickState oldState) {
		wasGrounded = maverick.grounded;

		if (!maverick.grounded && !usesDefaultLand) {
			canLandCustom = true;
		}
		if (oldState is MFly)
		{
			wasFlying = true;
		}
		if (stopMoving)
		{
			maverick.stopMoving();
		}
		if (!string.IsNullOrEmpty(enterSound))
		{
			maverick.playSound(enterSound, forcePlay: false, sendRpc: true);
		}
		if (!useGravity)
		{
			maverick.useGravity = false;
		}
		if (stopMovingOnEnter)
		{
			maverick.stopMoving();
		}
	}

	public virtual void onExit(MaverickState newState)
	{
		if (maverick is NeonTiger nt && !(newState is MJumpStart) && !(newState is MJump) && !(newState is MFall) && !(newState is NeonTPounceState) && !(newState is NeonTAirClawState))
		{
			nt.isDashing = false;
		}
		if (!useGravity) {
			maverick.useGravity = true;
		}
		if (maverick.commandMode != (int)MaverickModeId.Summoner &&
			maverick.commandMode != (int)MaverickModeId.Striker
		) {
			return;
		}
		if (this is not MLand &&
			this is not DrDopplerUncoatState && 
			this is not MEnter &&
			this is not MRun &&
			this is not MFly &&
			this is not MHurt &&
			this is not MIdle &&
			this is not MFall &&
			this is not MJump &&
			this is not MJumpStart &&
			triggerAiCooldown == false && (
			newState is MIdle ||
			newState is MFall ||
			newState is MLand ||
			newState is MRun |
			newState is MFly ||
			newState is MHurt ||
			newState is MJump ||
			newState is MJumpStart ||
			newState is MLand
		)) {
			if (maverick.commandMode == (int)MaverickModeId.Striker) {
				maverick.autoExit = true;
			} else {
				maverick.aiCooldown = maverick.maxAICooldown;
			}
		}
	}

	public bool inTransition()
	{
		if (!string.IsNullOrEmpty(transitionSprite) && sprite == transitionSprite && maverick?.sprite?.name != null)
		{
			return maverick.sprite.name.Contains(transitionSprite);
		}
		return false;
	}

	public float getJumpModifier()
	{
		if (jumpFramesHeld == 1)
		{
			return 1f;
		}
		if (jumpFramesHeld == 2)
		{
			return 1f;
		}
		if (jumpFramesHeld == 3)
		{
			return 1.01f;
		}
		if (jumpFramesHeld == 4)
		{
			return 1.015f;
		}
		if (jumpFramesHeld == 5)
		{
			return 1.02f;
		}
		if (jumpFramesHeld == 6)
		{
			return 1.025f;
		}
		if (jumpFramesHeld == 7)
		{
			return 1.05f;
		}
		if (jumpFramesHeld == 8)
		{
			return 1.1f;
		}
		if (jumpFramesHeld == 9)
		{
			return 1.25f;
		}
		if (jumpFramesHeld >= 10)
		{
			return 1.5f;
		}
		return 0f;
	}

	public bool isHoldStateOver(float minTime, float maxTime, float aiTime, string control)
	{
		if (isAI)
		{
			return stateTime > aiTime;
		}
		if (!(stateTime > maxTime))
		{
			if (!input.isHeld(control, player))
			{
				return stateTime > minTime;
			}
			return false;
		}
		return true;
	}

	public void genericJumpCode() {
		bool canJump = (
			maverick.grounded ||
			maverick.canDoubleJump && maverick.airJumpNum > 0
		);
		bool jumpPressed = input.isPressed("jump", player);
		if (canJump && jumpPressed) {
			maverick.vel.y = -maverick.getJumpPower();
			maverick.playSound("jump", sendRpc: true);
		}
	}

	public void attackJump() {
		bool canJump = (
			maverick.grounded ||
			maverick.canDoubleJump && maverick.airJumpNum > 0
		);
		if (canJump && maverick.input.isPressed("jump", player)) {
			maverick.grounded = false;
			if (maverick.isHeavy) {
				canLandCustom = true;
			}
			maverick.vel.y = -maverick.getJumpPower() * maverick.getYMod();
			if (jumpSprite != null) {
				maverick.changeSpriteFromName(jumpSprite, landJumpFrameReset);
			}
			maverick.playSound("jump", sendRpc: true);
		}
	}

	public void genericJumpCharge() {
		if (!maverick.grounded) {
			return;
		}
		bool jumpHeld = input.isHeld("jump", player);
		if (jumpHeld) {
			jumpFramesHeld++;
			if (jumpFramesHeld > 10) {
				jumpHeld = false;
			}
		}
		if (!jumpHeld && jumpFramesHeld > 0) {
			maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier();
			jumpFramesHeld = 0;
		}
	}

	public void landingCode() {
		if (maverick is VoltCatfish vc) {
			if (!vc.bouncedOnce) {
				vc.bouncedOnce = true;
				vc.playSound("jump", forcePlay: false, sendRpc: true);
				maverick.changeState(new VoltCBounce(), ignoreCooldown: true);
				return;
			}
			vc.bouncedOnce = false;
		}
		if (maverick.isFlying && maverick.canFly) {
			maverick.isFlying = false;
		}
		maverick.dashSpeed = 1f;
		maverick.changeState(new MLand(maverick.landingVelY));
	}

	public void inAttackLandingCode() {
		if (usesDefaultLand && !canStompLand || !player.ownedByLocalPlayer) {
			return;
		}
		if (maverick.grounded && !wasGrounded) {
			canLandCustom = true;
		}
		if (!maverick.grounded || !canLandCustom) {
			return;
		}
		canLandCustom = false;
		if (maverick.hasSuperStomp && maverick.deltaPos.y >= 3.5f) {
			Weapon stompWeapon = null;
			if (maverick is FlameMammoth fm) {
				stompWeapon = fm.stompWeapon;
			}
			if (maverick is BlizzardBuffalo bb) {
				stompWeapon = bb.meleeWeapon;
			}
			if (stompWeapon != null) {
				new FlameMStompShockwave(
					stompWeapon, maverick.pos, maverick.xDir,
					player, player.getNextActorNetId(), rpc: true
				);
			}
		}
		if (maverick.isHeavy) {
			MvrkStompWpId type = MvrkStompWpId.Gator;

			if (maverick is WheelGator) {
				type = MvrkStompWpId.Gator;
			} else if (maverick is FlameMammoth) {
				type = MvrkStompWpId.Mammoth;
			} else if (maverick is SparkMandrill) {
				type = MvrkStompWpId.Mandrill;
			} else if (maverick is TunnelRhino) {
				type = MvrkStompWpId.Rhino;
			} else if (maverick is GravityBeetle) {
				type = MvrkStompWpId.Beetle;
			}
			bool isHeavy = true;
			if (maverick.deltaPos.y >= 3.5) {
				maverick.shakeCamera(sendRpc: true);
				maverick.playSound("crash", forcePlay: false, sendRpc: true);
			} else {
				maverick.playSound("land", forcePlay: false, sendRpc: true);
				isHeavy = false;
			}
			new GatorStomp(
				isHeavy, type, maverick.weapon,
				maverick.pos.clone(),
				maverick.xDir, player,
				player.getNextActorNetId(), true
			);
		} else if (usesDefaultLand) {
			return;
		} else if (maverick is BubbleCrab crab && crab.shield != null) {
			crab.shield.startShieldBounceY();
			crab.playSound("bcrabBounce", forcePlay: false, sendRpc: true);
		} else {
			maverick.playSound("land", forcePlay: false, sendRpc: true);
		}
		if (maverick.isFlying && maverick.canFly) {
			maverick.isFlying = false;
		}
		maverick.dashSpeed = 1;
	}

	public void airCode(bool canMove = true) {
		if (player == null || maverick == null) {
			return;
		}
		if (maverick.grounded) {
			landingCode();
			return;
		}
		if (Global.level.checkCollisionActor(maverick, 0f, 0f - maverick.getYMod()) != null && maverick.vel.y * maverick.getYMod() < 0f) {
			maverick.vel.y = 0f;
		}
		Point move = new Point(0f, 0f);
		if (canMove) {
			MWallKick wallKick = this as MWallKick;
			float dPadDirX = maverick.checkXDir();

			if (dPadDirX == -1) {
				if (wallKick == null || wallKick.kickSpeed <= 0f) {
					move.x = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed() * maverick.getAirSpeed();
					maverick.xDir = -1;
				}
			}
			if (dPadDirX == 1 && (wallKick == null || wallKick.kickSpeed >= 0f)) {
				move.x = maverick.getRunSpeed() * maverick.getDashSpeed() * maverick.getAirSpeed();
				maverick.xDir = 1;
			}
		}
		if (maverick.canFly && (input.isPressed("jump", player) && !isAI) && maverick.ctfFlag == null) {
			maverick.changeState(new MFly());
			return;
		}
		if (maverick.canClimb) {
			climbIfCheckClimbTrue();
		}
		if (move.magnitude > 0f) {
			maverick.move(move);
		}
		wallClimbCode();
	}

	public void climbIfCheckClimbTrue()
	{
		if (!maverick.grounded &&
			!(this is StingCClimb) &&
			checkClimb() &&
			(input.isPressed("jump", player) || hitLadder && input.isHeld("up", player))
		) {
			if (maverick.grounded)
			{
				maverick.incPos(new Point(0f, -7.5f));
			}
			maverick.changeState(new StingCClimb());
		}
	}

	public bool checkClimb()
	{
		Rect rect = maverick.collider.shape.getRect();
		rect.x1 += 10f;
		rect.x2 -= 10f;
		rect.y1 += 15f;
		rect.y2 -= 15f;
		Shape shape = rect.getShape();
		List<CollideData> ladders = Global.level.getTriggerList(maverick, 0f, 0f, null, typeof(Ladder));
		List<CollideData> backwallZones = ((maverick is StingChameleon) ? Global.level.getTriggerList(shape, typeof(BackwallZone)) : new List<CollideData>());
		if (ladders.Count > 0 || (backwallZones.Count > 0 && !backwallZones.Any((CollideData bw) => (bw.gameObject as BackwallZone).isExclusion)))
		{
			if (ladders.Count > 0)
			{
				hitLadder = true;
			}
			return true;
		}
		return false;
	}

	public void wallClimbCode()
	{
		if (!maverick.canClimbWall)
		{
			wallKickCode();
			return;
		}
		if ((input.isPressed("left", player) && !player.isAI) || (input.isHeld("left", player) && (maverick.vel.y > -150f || lastLeftWallCollider == null)))
		{
			if (maverick.canClimbWall)
			{
				if (lastLeftWallCollider != null)
				{
					maverick.changeState(new MWallSlide(-1, lastLeftWall));
				}
			}
			else if (lastLeftWallCollider != null && input.isPressed("jump", player) && Global.maverickWallClimb)
			{
				maverick.vel.y = (0f - maverick.getJumpPower()) * maverick.getYMod();
				maverick.changeState(new MWallKick(1, "jump"));
			}
		}
		else
		{
			if ((!input.isPressed("right", player) || player.isAI) && (!input.isHeld("right", player) || (!(maverick.vel.y > -150f) && lastRightWallCollider != null)))
			{
				return;
			}
			if (maverick.canClimbWall)
			{
				if (lastRightWallCollider != null)
				{
					maverick.changeState(new MWallSlide(1, lastRightWall));
				}
			}
			else if (lastRightWallCollider != null && input.isPressed("jump", player) && Global.maverickWallClimb)
			{
				maverick.vel.y = (0f - maverick.getJumpPower()) * maverick.getYMod();
				maverick.changeState(new MWallKick(-1, "jump"));
			}
		}
	}

	public void wallKickCode() {
		if (!maverick.reversedGravity && maverick.vel.y < 27f) {
			return;
		} else if (maverick.reversedGravity && maverick.vel.y > -27f) {
			return;
		}
		if (isNearWall()
			&& (input.isPressed("jump", player) || maverick.aiBehavior != MaverickAIBehavior.Control)
		) {
			float wallkKickAnimPosY = -5;
			if (maverick.reversedGravity) {
				wallkKickAnimPosY = -maverick.sprite.getCurrentFrame().rect.h() + 5;
			}
			new Anim(
				maverick.pos.addxy(9 * maverick.xDir, wallkKickAnimPosY), "wall_sparks",
				maverick.xDir, player.getNextActorNetId(),
				destroyOnEnd: true, sendRpc: true
			);
			maverick.pos.x += -maverick.xDir;
			maverick.wallKickSpeed = maverick.wallKickSpeed = -maverick.xDir * maverick.maxWallKickSpeed;
			maverick.vel.y = -0.9f * maverick.getJumpPower() * maverick.getYMod();
			maverick.changeState(new MJump(isWallKick: true));
			maverick.playSound("jump", sendRpc: true);
		}
	}

	public virtual bool isNearWall() {
		int movedir = 0;
		if (!isAI) {
			if (input.isHeld("left", player)) movedir -= 1;
			if (input.isHeld("right", player)) movedir += 1;
		} else {
			movedir = maverick.xDir;
		}
		if (movedir != 0) {
			List<CollideData> hits = Global.level.checkCollisionsActor(maverick, movedir, 0);
			foreach (CollideData colObj in hits) {
				if (colObj.gameObject is Wall wall && wall.collider.isClimbable) {
					return true;
				}
			}
		}
		return false;
	}

	public void commonGroundCode()
	{
		if (!maverick.grounded)
		{
			maverick.changeState(new MFall());
		}
	}

	public void groundCode()
	{
		commonGroundCode();
		if (maverick.isAttacking())
		{
			return;
		}
		if (input.isPressed("jump", player))
		{
			maverick.changeState(new MJumpStart());
		}
		else if (input.isPressed("up", player) && maverick.canFly && maverick.ctfFlag == null)
		{
			maverick.dashSpeed = 1;
			maverick.stopMoving();
			maverick.incPos(new Point(0f, -10f));
			maverick.changeState(new MFly());
		}
		else if (input.isPressed("taunt", player))
		{
			maverick.changeState(new MTaunt());
		}
		else if (player.input.isPressed("down", player) && !maverick.canClimb)
		{
			maverick.checkLadderDown = true;
			List<CollideData> ladders2 = Global.level.getTriggerList(maverick, 0f, 1f, null, typeof(Ladder));
			if (ladders2.Count > 0)
			{
				Rect rect2 = ladders2[0].otherCollider.shape.getRect();
				float xDist2 = (rect2.x1 + rect2.x2) / 2f - maverick.pos.x;
				if (MathF.Abs(xDist2) < 10f && Global.level.checkCollisionActor(maverick, xDist2, 30f) == null)
				{
					maverick.move(new Point(xDist2, 1f), useDeltaTime: false);
				}
			}
			maverick.checkLadderDown = false;
		}
		else if (player.input.isPressed("down", player) && maverick.canClimb)
		{
			maverick.checkLadderDown = true;
			List<CollideData> ladders = Global.level.getTriggerList(maverick, 0f, 1f, null, typeof(Ladder));
			if (ladders.Count > 0)
			{
				Rect rect = ladders[0].otherCollider.shape.getRect();
				float snapX = (rect.x1 + rect.x2) / 2f;
				float xDist = snapX - maverick.pos.x;
				if (MathF.Abs(xDist) < 10f && Global.level.checkCollisionActor(maverick, xDist, 30f) == null)
				{
					maverick.changeState(new StingCClimb());
					maverick.move(new Point(0f, 30f), useDeltaTime: false);
					player.character.stopCamUpdate = true;
					maverick.changePos(new Point(snapX, maverick.pos.y));
					if (maverick.player == Global.level.mainPlayer)
					{
						Global.level.lerpCamTime = 0.25f;
					}
				}
			}
			maverick.checkLadderDown = false;
		}
		else if (maverick.canClimb)
		{
			climbIfCheckClimbTrue();
		}
	}

	public MorphMBeamProj morphMothBeam(Point shootPos, bool isGround)
	{
		maverick.playSound("morphmBeam", forcePlay: false, sendRpc: true);
		Point inputDir = input.getInputDir(player);
		Point shootDir = (inputDir.isZero() ? (isGround ? new Point(maverick.xDir, 0f) : new Point(0f, 1f)) : ((inputDir.x != 0f || inputDir.y != -1f) ? inputDir : new Point(maverick.xDir, -1f)));
		if (shootDir.x != 0f)
		{
			shootDir.x = maverick.xDir;
		}
		return new MorphMBeamProj(
			maverick.weapon, maverick, shootPos, shootPos.add(shootDir.normalize().times(150f)),
			maverick.xDir, player, player.getNextActorNetId(), rpc: true
		);
	}

	public CollideData checkCollision(float x, float y, bool autoVel = false)
	{
		Level level = Global.level;
		Maverick actor = maverick;
		bool autoVel2 = autoVel;
		return level.checkCollisionActor(actor, x, y, null, autoVel2);
	}

	public CollideData checkCollisionSlide(float x, float y)
	{
		CollideData hitWall = Global.level.checkCollisionActor(maverick, x, y, null, autoVel: true);
		if (maverick.deltaPos.isCloseToZero(1f) && stateFrame > 1)
		{
			return hitWall;
		}
		return null;
	}

	public CollideData checkCollisionNormal(float x, float y)
	{
		CollideData hitWall = checkCollisionSlide(x, y);
		if (hitWall == null)
		{
			return null;
		}
		Point hitPoint = hitWall.getHitPointSafe();
		IOrderedEnumerable<Point> orderedEnumerable = from p in maverick.collider.shape.getRect().getPoints()
			orderby p.distanceTo(hitPoint)
			select p;
		Point raycastDir = new Point(x, y).normalize().times(25f);
		foreach (Point origin in orderedEnumerable)
		{
			CollideData hitWall2 = Global.level.raycast(origin, origin.add(raycastDir), new List<Type> { typeof(Wall) });
			if (hitWall2?.gameObject == hitWall.gameObject)
			{
				hitWall.hitData = hitWall2.hitData;
				return hitWall;
			}
		}
		return hitWall;
	}
	
	public void airControl() {
		if (player == null || maverick.grounded) {
			releasedJumpOnce = false;
			return;
		}
		if (!isAI && !releasedJumpOnce &&
			!maverick.input.isHeld("jump", player) &&
			maverick.vel.y * maverick.getYMod() < 1
		) {
			maverick.vel.y *= 0.5f;
			releasedJumpOnce = true;
		}
		maverick.stopOnCeilingHit();
	}

	public void airMove() {
		if (player == null || maverick.grounded) {
			releasedJumpOnce = false;
			return;
		}
		airControl();

		Point amount = new Point(0f, 0f);
		float dPadDirX = maverick.checkXDir();

		if (dPadDirX == -1) {
			amount.x = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed();
			maverick.xDir = -1;
		} else if (dPadDirX == 1) {
			amount.x = maverick.getRunSpeed() * maverick.getDashSpeed();
			maverick.xDir = 1;
		}
		if (amount.magnitude > 0f) {
			maverick.move(amount);
		}
	}

	public virtual bool trySetGrabVictim(Actor grabbed)
	{
		return false;
	}

	public Actor getGrabVictim(Actor victim) {
		if (victim == null) {
			return null;
		}
		if (victim is Character && victim.sprite.name.EndsWith("_grabbed")) {
			return victim;
		}
		if (victim is Maverick mvrk && mvrk.isInGrabState) {
			return victim;
		}
		return null;
	}
}
