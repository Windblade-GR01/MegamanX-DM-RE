using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MaverickState
{
	public string sprite;

	public string defaultSprite;

	public string transitionSprite;

	public float stateTime;

	public int stateFrame;

	public float framesJumpNotHeld;

	public float flySoundTime;

	public string enterSound;

	public bool stopMoving;

	public bool canEnterSelf = true;

	public bool useGravity = true;

	public bool superArmor;

	public float consecutiveWaitTime;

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

	public MaverickState(string sprite, string transitionSprite = null)
	{
		this.sprite = (string.IsNullOrEmpty(transitionSprite) ? sprite : transitionSprite);
		this.transitionSprite = transitionSprite;
		defaultSprite = sprite;
		stateTime = 0f;
	}

	public virtual void update()
	{
		inAttackLandingCode();

		if (inTransition())
		{
			maverick.frameSpeed = 1f;
			if (maverick.isAnimOver() && !Global.level.gameMode.isOver)
			{
				sprite = defaultSprite;
				maverick.changeSpriteFromName(sprite, resetFrame: true);
			}
		}
		stateTime += Global.spf;
		stateFrame++;
		if (!maverick.canClimbWall)
		{
			return;
		}
		CollideData lastLeftWallData = Global.level.checkCollisionActor(maverick, (0f - Global.spf) * 60f, 0f);
		lastLeftWallCollider = lastLeftWallData?.collider;
		if (lastLeftWallCollider != null && !lastLeftWallCollider.isClimbable)
		{
			lastLeftWallCollider = null;
		}
		lastLeftWall = lastLeftWallData?.gameObject as Wall;
		CollideData lastRightWallData = Global.level.checkCollisionActor(maverick, Global.spf * 60f, 0f);
		lastRightWallCollider = lastRightWallData?.collider;
		if (lastRightWallCollider != null && !lastRightWallCollider.isClimbable)
		{
			lastRightWallCollider = null;
		}
		lastRightWall = lastRightWallData?.gameObject as Wall;
		if (Global.level.movingPlatforms.Count <= 0)
		{
			return;
		}
		CollideData leftWallPlat = Global.level.checkCollisionActor(maverick, (0f - Global.spf) * 300f, 0f);
		if (leftWallPlat?.gameObject is Wall)
		{
			Wall wall2 = leftWallPlat.gameObject as Wall;
			if (wall2.isMoving)
			{
				maverick.move(wall2.deltaMove);
				lastLeftWallCollider = wall2.collider;
			}
		}
		CollideData rightWallPlat = Global.level.checkCollisionActor(maverick, Global.spf * 300f, 0f);
		if (rightWallPlat?.gameObject is Wall)
		{
			Wall wall = rightWallPlat.gameObject as Wall;
			if (wall.isMoving)
			{
				maverick.move(wall.deltaMove);
				lastRightWallCollider = wall.collider;
			}
		}
	}

	public virtual bool canEnter(Maverick maverick)
	{
		if (!canEnterSelf && maverick.state.GetType() == GetType())
		{
			return false;
		}
		return true;
	}

	public virtual void onEnter(MaverickState oldState)
	{
		if (!maverick.grounded
			&& ((this is not MIdle
			&& this is not MFall
			&& this is not MJump
			&& this is not MRun
			&& this is not MDie
			&& this is not MEnter
			&& this is not MJumpStart
			&& this is not MLand)
			|| maverick is WheelGator
		)) {
			canLandCustom = true;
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
	}

	public virtual void onExit(MaverickState newState)
	{
		if (!(this is MLand) && !(this is MEnter) && (newState is MIdle || newState is MFall))
		{
			maverick.aiCooldown = maverick.maxAICooldown;
			if (player.isStriker())
			{
				maverick.autoExit = true;
			}
		}
		if (!useGravity)
		{
			maverick.useGravity = true;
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

	public void genericJumpCode()
	{
		if (!maverick.grounded)
		{
			return;
		}
		bool jumpHeld = input.isHeld("jump", player);
		if (jumpHeld)
		{
			jumpFramesHeld++;
			if (jumpFramesHeld > 10)
			{
				jumpHeld = false;
			}
		}
		if (!jumpHeld && jumpFramesHeld > 0)
		{
			maverick.vel.y = (0f - maverick.getJumpPower()) * getJumpModifier();
			jumpFramesHeld = 0;
		}
	}

	public void landingCode()
	{
		if (maverick.isHeavy && maverick is not WheelGator)
		{
			maverick.shakeCamera(sendRpc: true);
			maverick.playSound("crash", forcePlay: false, sendRpc: true);
		}
		if (maverick is FlameMammoth fm)
		{
			new FlameMStompShockwave(fm.stompWeapon, fm.pos, fm.xDir, player, player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isFlying && maverick.canFly) {
			maverick.isFlying = false;
			maverick.useGravity = true;
			maverick.dashSpeed = 1;
		}
		maverick.dashSpeed = 1f;
		maverick.changeState(new MLand(maverick.landingVelY));
	}

	public void inAttackLandingCode() {
		if (!maverick.grounded || !canLandCustom || !player.ownedByLocalPlayer) {
			return;
		}
		canLandCustom = false;
		if (maverick.isHeavy) {
			if (maverick is WheelGator) {
				new GatorStomp(
					0, GatorStompWeapon.obj,
					maverick.pos.clone(),
					maverick.xDir, player,
					player.getNextActorNetId(), true
				);
			} else if (maverick is FlameMammoth) {
				new GatorStomp(
					2, MammothLandStompWeapon.obj,
					maverick.pos.clone(),
					maverick.xDir, player,
					player.getNextActorNetId(), true
				);
			} else {
				new GatorStomp(
					1, MandrillLandStompWeapon.obj,
					maverick.pos.clone(),
					maverick.xDir, player,
					player.getNextActorNetId(), true
				);
			}
			maverick.shakeCamera(sendRpc: true);
			maverick.playSound("crash", forcePlay: false, sendRpc: true);
		}
		if (maverick is FlameMammoth fm) {
			new FlameMStompShockwave(fm.stompWeapon, fm.pos, fm.xDir, player, player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isFlying && maverick.canFly) {
			maverick.isFlying = false;
			maverick.useGravity = true;
		}
		maverick.dashSpeed = 1;
	}

	public void airCode()
	{
		if (player == null || maverick == null)
		{
			return;
		}
		if (maverick.grounded)
		{
			landingCode();
			return;
		}
		if (Global.level.checkCollisionActor(maverick, 0f, 0f - maverick.getYMod()) != null && maverick.vel.y * maverick.getYMod() < 0f)
		{
			maverick.vel.y = 0f;
		}
		Point move = new Point(0f, 0f);
		MWallKick wallKick = this as MWallKick;
		if (input.isHeld("left", player))
		{
			if (maverick.wallKickSpeed == 0 && (wallKick == null || wallKick.kickSpeed <= 0f))
			{
				move.x = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed();
				maverick.xDir = -1;
			}
		}
		else if (maverick.wallKickSpeed == 0 && (input.isHeld("right", player) && (wallKick == null || wallKick.kickSpeed >= 0f)))
		{
			move.x = maverick.getRunSpeed() * maverick.getDashSpeed();
			maverick.xDir = 1;
		}
		if (maverick.canFly) {
			if (input.isPressed("jump", player)
				&& (maverick.aiBehavior == MaverickAIBehavior.Control
					|| (maverick.isFlying && (!player.isPuppeteer() || maverick.isHyperMaverick))
				)
			) {
				maverick.stopMoving();
				maverick.dashSpeed = 1;
				maverick.isFlying = !maverick.isFlying;
				maverick.useGravity = !maverick.isFlying;
				if (maverick.isFlying == false)
					maverick.changeSpriteFromName("fall", (sprite != "fly" && sprite != "fly2"));
			}
		}
		if (maverick.isFlying && maverick.canFly) {
			string flySpr = "fall";
			string flySpr2 = "fall2";
			if (maverick is StormEagle) {
				flySpr = "fly";
				flySpr2 =  "fly2";
			}
			
			flySoundCode();
			if (maverick.ammo > 0f)
			{
				if (input.isHeld("up", player))
				{
					if (maverick.pos.y > -5f)
					{
						move.y = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed();
					}
				}
				else if (input.isHeld("down", player))
				{
					move.y = maverick.getRunSpeed() * maverick.getDashSpeed();
				}
			}
			else
			{
				move.y = maverick.getRunSpeed() * maverick.getDashSpeed();
			}
			if (!maverick.isUnderwater())
			{
				move.x *= 1.25f;
			}
			else
			{
				move.x *= 0.75f;
				move.y *= 0.75f;
				maverick.frameSpeed = 0.75f;
			}
			if (move.y != 0f)
			{
				if (sprite != flySpr2)
					maverick.changeSpriteFromName(flySpr2, resetFrame: (sprite != flySpr && sprite != "fall"));
			}
			else if (sprite != flySpr)
			{
				maverick.changeSpriteFromName(flySpr, resetFrame: (sprite != flySpr2 && sprite != "fall"));
			}
		}
		if (maverick.canClimb)
		{
			climbIfCheckClimbTrue();
		}
		if (move.magnitude > 0f)
		{
			maverick.move(move);
		}
		wallClimbCode();
	}

	public void climbIfCheckClimbTrue()
	{
		if (input.isHeld("up", player) && !(this is StingCClimb) && checkClimb())
		{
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
		List<CollideData> backwallZones = Global.level.getTriggerList(shape, typeof(BackwallZone));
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

	public void flySoundCode()
	{
		if (!maverick.canFly)
		{
			return;
		}
		flySoundTime -= Global.spf;
		if (!(flySoundTime < 0f))
		{
			return;
		}
		flySoundTime = 0.5f;
		if (!maverick.isUnderwater())
		{
			if (maverick is StormEagle)
			{
				maverick.playSound("stormeFlap", forcePlay: false, sendRpc: true);
			}
			else if (maverick is MorphMoth)
			{
				maverick.playSound("morphmFlap", forcePlay: false, sendRpc: true);
			}
		}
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
			if (lastLeftWallCollider != null)
			{
				maverick.changeState(new MWallSlide(-1, lastLeftWall));
			}
		}
		else if (((input.isPressed("right", player) && !player.isAI) || (input.isHeld("right", player) && (maverick.vel.y > -150f || lastRightWallCollider == null))) && lastRightWallCollider != null)
		{
			maverick.changeState(new MWallSlide(1, lastRightWall));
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
		if (input.isPressed("jump", player) 
			&& !(maverick.canFly && input.isPressed("up", player))
		) {
			maverick.changeState(new MJumpStart());
		}
		else if (input.isPressed("up", player) && maverick.canFly)
		{
			maverick.isFlying = true;
			maverick.dashSpeed = 1;
			maverick.stopMoving();
			maverick.incPos(new Point(0f, -10f));
			maverick.changeState(new MFall());
		}
		else if (input.isPressed("taunt", player))
		{
			maverick.changeState(new MTaunt());
		}
		else if (player.input.isPressed("down", player) && maverick.canClimb)
		{
			maverick.checkLadderDown = true;
			List<CollideData> ladders = Global.level.getTriggerList(maverick, 0f, 1f, null, typeof(Ladder));
			if (ladders.Count > 0)
			{
				Rect rect = ladders[0].collider.shape.getRect();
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
		return new MorphMBeamProj(maverick.weapon, shootPos, shootPos.add(shootDir.normalize().times(150f)), maverick.xDir, player, player.getNextActorNetId(), rpc: true);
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
	
	public void airMove() {
		if (player == null || maverick.grounded) {
			return;
		}
		Point amount = new Point(0f, 0f);

		if (input.isHeld("left", player))
		{
				amount.x = (0f - maverick.getRunSpeed()) * maverick.getDashSpeed();
				maverick.xDir = -1;
		}
		else if (input.isHeld("right", player))
		{
			amount.x = maverick.getRunSpeed() * maverick.getDashSpeed();
			maverick.xDir = 1;
		}

		if (amount.magnitude > 0f)
		{
			maverick.move(amount);
		}
	}
}
