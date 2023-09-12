using System;

namespace MMXOnline;

public class RideChaser : Actor, IDamagable
{
	public float health = 24f;

	public float maxHealth = 24f;

	public float healAmount;

	public float healTime;

	public Character character;

	public float selfDestructTime;

	public float maxSelfDestructTime = 10f;

	public Anim hawkElec;

	public float enterCooldown;

	public bool claimed;

	public bool isExploding;

	public int neutralId;

	public Weapon gunWeapon;

	public Weapon hitWeapon;

	public float slowdownTime;

	public bool mountedOnce;

	private float xMomentum;

	private float bounceSpeed;

	private int stuckFrames;

	private float soundTime;

	private bool isShooting;

	private float shootTime;

	private bool isJumping;

	private bool isDashing;

	public bool isTurning;

	private float speed;

	private int destXDir;

	private float inclineTime;

	private const float maxInclineTime = 0.15f;

	private float jumpTime;

	private Point? lastInclineVec;

	private GameObject lastInclineObj;

	private const float jumpInterval = 0.15f;

	private Sprite rideChaserSparkSprite = Global.sprites["ridechaser_sparks"].clone();

	private Sprite rideChaserBoostSprite = Global.sprites["ridechaser_boost"].clone();

	public int drawState;

	public Player player => character?.player;

	public static Weapon getGunWeapon()
	{
		return new Weapon(WeaponIds.RideChaserGun, 170);
	}

	public RideChaser(Player owner, Point pos, int neutralId, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base("ridechaser_idle", pos, netId, ownedByLocalPlayer, dontAddToLevel: true)
	{
		netOwner = owner;
		health = maxHealth;
		gunWeapon = getGunWeapon();
		hitWeapon = new Weapon(WeaponIds.RideChaserHit, 169);
		this.neutralId = neutralId;
		useFrameProjs = true;
		splashable = true;
		Global.level.addGameObject(this);
		netActorCreateId = NetActorCreateId.RideChaser;
		if (sendRpc)
		{
			createActorRpc(owner.id);
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		updateProjectileCooldown();
		fadeXMomentum();
		Helpers.decrementTime(ref slowdownTime);
		if (selfDestructTime > 0f)
		{
			int flashFrequency = 30;
			if (selfDestructTime < 3f)
			{
				flashFrequency = 60;
			}
			else if (selfDestructTime >= 3f && selfDestructTime < 6f)
			{
				flashFrequency = 30;
			}
			else if (selfDestructTime >= 6f && selfDestructTime < 8f)
			{
				flashFrequency = 15;
			}
			else if (selfDestructTime >= 8f)
			{
				flashFrequency = 5;
			}
			if (Global.frameCount % flashFrequency == 0)
			{
				addRenderEffect(RenderEffectType.Hit);
			}
			else
			{
				removeRenderEffect(RenderEffectType.Hit);
			}
			selfDestructTime += Global.spf;
			if (selfDestructTime >= maxSelfDestructTime)
			{
				explode();
				destroySelf();
				return;
			}
		}
		if (isUnderwater() && selfDestructTime == 0f)
		{
			if (hawkElec == null)
			{
				hawkElec = new Anim(pos.addxy(0f, 0f), "hawk_elec", 1, null, destroyOnEnd: false);
			}
			selfDestructTime = Global.spf;
		}
		if (hawkElec != null)
		{
			hawkElec.changePos(pos.addxy(0f, -10f));
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (pos.y > Global.level.killY)
		{
			incPos(new Point(0f, 50f));
			applyDamage(null, null, 2000f, null);
		}
		Helpers.decrementTime(ref enterCooldown);
		if (isExploding)
		{
			return;
		}
		if (character != null)
		{
			if (health >= maxHealth)
			{
				healAmount = 0f;
			}
			if (healAmount > 0f && health > 0f)
			{
				healTime += Global.spf;
				if ((double)healTime > 0.05)
				{
					healTime = 0f;
					healAmount -= 1f;
					health = Helpers.clampMax(health + 1f, maxHealth);
					if (player == Global.level.mainPlayer)
					{
						playSound("heal");
					}
				}
			}
		}
		if (Global.level.isRace() && character?.charState is Die)
		{
			destroySelf();
			explode();
			return;
		}
		if (character != null && (character.destroyed || character.rideChaser != this || !(character.charState is InRideChaser)))
		{
			enterCooldown = 0.5f;
			character.rideChaser = null;
			removeCharacter();
		}
		if (Global.level.isRace() && Global.level.gameMode.setupTime > 0f)
		{
			return;
		}
		if (character != null)
		{
			driveCode(out var shouldDrawIncline, out var shouldDrawShoot, out var shouldDrawIdle, out var inclineFrameIndex);
			if (shouldDrawIncline && shouldDrawShoot)
			{
				changeSpriteIfDifferent("ridechaser_incline_shoot", resetFrame: false);
				character.changeSpriteFromNameIfDifferent("rc_incline", resetFrame: true);
				base.frameIndex = inclineFrameIndex;
				if (inclineFrameIndex < 1 || character.frameIndex < inclineFrameIndex)
				{
					character.frameIndex = inclineFrameIndex;
				}
			}
			else if (shouldDrawIncline)
			{
				changeSpriteIfDifferent("ridechaser_incline", resetFrame: false);
				character.changeSpriteFromNameIfDifferent("rc_incline", resetFrame: true);
				base.frameIndex = inclineFrameIndex;
				if (inclineFrameIndex < 1 || character.frameIndex < inclineFrameIndex)
				{
					character.frameIndex = inclineFrameIndex;
				}
			}
			else if (shouldDrawShoot)
			{
				changeSpriteIfDifferent("ridechaser_idle_shoot", resetFrame: true);
				character.changeSpriteFromNameIfDifferent("rc_idle", resetFrame: true);
			}
			else if (shouldDrawIdle)
			{
				changeSpriteIfDifferent("ridechaser_idle", resetFrame: true);
				character.changeSpriteFromNameIfDifferent("rc_idle", resetFrame: true);
			}
		}
		if (character == null)
		{
			speed = Helpers.moveTo(speed, 0f, 300f * Global.spf, snap: true);
		}
		bounceSpeed = Helpers.moveTo(bounceSpeed, 0f, 600f * Global.spf, snap: true);
		Point moveAmount = new Point((float)xDir * speed, 0f);
		if (bounceSpeed > 0f)
		{
			moveAmount = new Point((float)(-xDir) * bounceSpeed, 0f);
		}
		moveAmount.x += xMomentum;
		bool hitSideWall = false;
		if (inclineTime == 0f)
		{
			if (sprite.hitboxes.Count > 0)
			{
				CollideData hit2 = Global.level.checkCollisionShape(sprite.hitboxes[0].shape, null);
				if (hit2 != null && hit2.isSideWallHit() && Math.Sign(hit2.getNormalSafe().x) != Math.Sign(moveAmount.x))
				{
					hitSideWall = true;
				}
			}
		}
		else
		{
			CollideData hit = Global.level.checkCollisionShape(base.globalCollider.shape, null);
			if (hit != null && hit.isSideWallHit() && Math.Sign(hit.getNormalSafe().x) != Math.Sign(moveAmount.x))
			{
				hitSideWall = true;
			}
		}
		if (!moveAmount.isZero() && !hitSideWall)
		{
			move(moveAmount);
		}
		if (MathF.Abs(deltaPos.x) < 0.1f && speed > 10f)
		{
			_ = deltaPos.y;
			_ = 0f;
		}
		if (hitSideWall)
		{
			stuckFrames++;
			if (stuckFrames >= 2)
			{
				if (character != null && canGetHurtFromCarCrash())
				{
					character.playSound("hurt", forcePlay: false, sendRpc: true);
					character.playSound("rcCrash", forcePlay: false, sendRpc: true);
					character.shakeCamera(sendRpc: true);
					character.applyDamage(null, null, 4f, null);
					applyDamage(null, null, 8f, 398);
					bounceSpeed = speed * 0.75f;
				}
				speed = 0f;
				stuckFrames = 0;
			}
		}
		else
		{
			stuckFrames = 0;
		}
		character?.changePos(pos);
	}

	public void addXMomentum(float moveX)
	{
		xMomentum = moveX;
	}

	public void fadeXMomentum()
	{
		xMomentum -= Global.spf * 400f;
		if (xMomentum < 0f)
		{
			xMomentum = 0f;
		}
	}

	public void driveCode(out bool shouldDrawIncline, out bool shouldDrawShoot, out bool shouldDrawIdle, out int inclineFrameIndex)
	{
		shouldDrawIncline = false;
		shouldDrawShoot = false;
		shouldDrawIdle = true;
		inclineFrameIndex = 0;
		if (bounceSpeed > 0f)
		{
			return;
		}
		float topSpeed = (isDashing ? 400 : 200);
		float acc = (isDashing ? 600 : 300);
		if (character.ctfFlag != null)
		{
			topSpeed *= 0.5f;
		}
		else if (slowdownTime > 0f)
		{
			topSpeed *= 0.75f;
		}
		if (!isTurning)
		{
			float incAmount = Global.spf * acc;
			if (speed < topSpeed)
			{
				speed += incAmount;
			}
			else if (speed > topSpeed)
			{
				speed -= incAmount;
			}
			if (MathF.Abs(speed - topSpeed) < incAmount * 2f)
			{
				speed = topSpeed;
			}
		}
		else
		{
			speed = Helpers.lerp(speed, 0f, Global.spf * 5f);
		}
		if (grounded && !isTurning)
		{
			if (!isDashing)
			{
				Helpers.decrementTime(ref soundTime);
				if (soundTime == 0f && !isWading())
				{
					playSound("rc", forcePlay: false, sendRpc: true);
					soundTime = 0.2f;
				}
			}
			else
			{
				Helpers.decrementTime(ref soundTime);
				if (soundTime == 0f)
				{
					playSound("rcDash", forcePlay: false, sendRpc: true);
					soundTime = 0.2f;
				}
			}
		}
		CollideData groundHit = Global.level.raycast(pos, pos.addxy(0f, 15f), Helpers.wallTypeList);
		if (lastInclineObj != null && groundHit?.gameObject != lastInclineObj && !isJumping && lastInclineVec.Value.y < 0f)
		{
			Point leapVel = lastInclineVec.Value.times(speed);
			vel.y = leapVel.y * 1.5f;
			jumpTime = 0.3f;
			isJumping = true;
			grounded = false;
		}
		if (groundHit != null && groundHit.getNormalSafe().isAngled())
		{
			inclineTime += Global.spf;
			if (inclineTime > 0.15f)
			{
				inclineTime = 0.15f;
			}
			lastInclineVec = groundHit.getNormalSafe().leftOrRightNormal(xDir);
			lastInclineObj = groundHit.gameObject;
		}
		else
		{
			Helpers.decrementTime(ref inclineTime);
			lastInclineVec = null;
			lastInclineObj = null;
		}
		if (!isTurning)
		{
			if (inclineTime > 0f)
			{
				shouldDrawIncline = true;
				if (inclineTime >= 0.15f)
				{
					inclineFrameIndex = 1;
				}
			}
			if (((player.input.isPressed("left", player) && xDir != -1) || (player.input.isPressed("right", player) && xDir != 1)) && !isJumping)
			{
				isTurning = true;
				isShooting = false;
				shootTime = 0f;
				destXDir = xDir * -1;
				changeSprite("ridechaser_turn", resetFrame: true);
				character.changeSpriteFromName("rc_turn", resetFrame: true);
				playSound("rcTurn", forcePlay: false, sendRpc: true);
				shouldDrawShoot = false;
				shouldDrawIncline = false;
				shouldDrawIdle = false;
				return;
			}
			if (!isShooting)
			{
				if (player.input.isHeld("shoot", player) && (sprite.name == "ridechaser_idle" || sprite.name == "ridechaser_incline"))
				{
					sprite.frameTime = 0f;
					isShooting = true;
					shootTime = 0f;
					shouldDrawShoot = true;
				}
			}
			else
			{
				shouldDrawShoot = true;
				if (shootTime == 0f)
				{
					new RCProj(gunWeapon, getFirstPOIOrDefault(), xDir, Helpers.clampMin0(speed - 150f), player, player.getNextActorNetId(), sendRpc: true);
					new Anim(getFirstPOIOrDefault(), "ridechaser_muzzle", xDir, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer: true, this);
					playSound("rcShoot", forcePlay: false, sendRpc: true);
				}
				shootTime += Global.spf;
				if (shootTime > 0.15f)
				{
					if (player.input.isHeld("shoot", player))
					{
						shootTime = 0f;
					}
					else
					{
						isShooting = false;
					}
				}
			}
			if (!isJumping)
			{
				if (player.input.isPressed("jump", player) && sprite.name != "ridechaser_turn" && grounded)
				{
					isJumping = true;
					vel.y = -225f;
				}
			}
			else
			{
				if (jumpTime < 0.15f && player.input.isHeld("jump", player))
				{
					vel.y = -225f;
				}
				jumpTime += Global.spf;
				if (jumpTime < 0.15f)
				{
					shouldDrawIncline = true;
				}
				else if (jumpTime >= 0.15f && jumpTime < 0.3f)
				{
					inclineFrameIndex = 1;
					shouldDrawIncline = true;
				}
				else if (jumpTime >= 0.3f && jumpTime < 0.45000002f)
				{
					shouldDrawIncline = true;
				}
				else if (jumpTime > 0.45000002f)
				{
					shouldDrawIncline = false;
				}
				if (grounded)
				{
					jumpTime = 0f;
					isJumping = false;
				}
			}
			if (!isDashing)
			{
				if (player.input.isHeld("dash", player) && character.ctfFlag == null)
				{
					isDashing = true;
				}
			}
			else if (!player.input.isHeld("dash", player))
			{
				isDashing = false;
			}
		}
		else
		{
			if (isAnimOver())
			{
				xDir *= -1;
				character.xDir = destXDir;
				isTurning = false;
			}
			shouldDrawIncline = false;
			shouldDrawShoot = false;
			shouldDrawIdle = false;
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		if (ownedByLocalPlayer)
		{
			drawState = 0;
			if (grounded && character != null && !isTurning)
			{
				if (!isDashing)
				{
					if (!isWading())
					{
						drawState = 1;
					}
				}
				else
				{
					drawState = 2;
				}
			}
		}
		if (drawState == 1)
		{
			rideChaserSparkSprite.update();
			rideChaserSparkSprite.draw(rideChaserSparkSprite.frameIndex, pos.x + x - (float)(19 * xDir), pos.y + y, xDir, 1, null, 1f, 1f, 1f, zIndex - 1);
		}
		else if (drawState == 2)
		{
			rideChaserBoostSprite.update();
			rideChaserBoostSprite.draw(rideChaserBoostSprite.frameIndex, pos.x + x - (float)(29 * xDir), pos.y + y - 10f, xDir, 1, null, 1f, 1f, 1f, zIndex - 1);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (isExploding || !canBeEntered() || enterCooldown != 0f || !(other.otherCollider.actor is Character chr) || !chr.canEnterRideChaser() || !(chr.charState is Fall fallState) || !(MathF.Abs(chr.pos.x - pos.x) < 15f))
		{
			return;
		}
		if (Global.serverClient != null)
		{
			if (claimed)
			{
				return;
			}
			if (!ownedByLocalPlayer && chr.ownedByLocalPlayer)
			{
				fallState.setLimboVehicleCheck(this);
				return;
			}
			if (!ownedByLocalPlayer || !chr.ownedByLocalPlayer)
			{
				return;
			}
		}
		putCharInRideChaser(chr);
	}

	public override Collider getGlobalCollider()
	{
		return new Collider(new Rect(0f, 0f, 5f, 26f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public void removeCharacter()
	{
		character = null;
		claimed = false;
		changeSpriteIfDifferent("ridechaser_idle", resetFrame: true);
		isShooting = false;
		isDashing = false;
		isJumping = false;
		isTurning = false;
		inclineTime = 0f;
		jumpTime = 0f;
		stuckFrames = 0;
	}

	public void addHealth(float amount)
	{
		healAmount += amount;
	}

	public void explode()
	{
		if (!isExploding)
		{
			isExploding = true;
			playSound("rcExplode");
			Anim.createGibEffect("ridechaser_piece", getCenterPos(), netOwner);
			new ExplodeDieEffect(player ?? netOwner, getCenterPos(), getCenterPos(), "empty", 1, zIndex, isExploderVisible: false, 35, 0.5f, isMaverick: false);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		hawkElec?.destroySelf();
	}

	public bool canBeEntered()
	{
		return character == null;
	}

	public void putCharInRideChaser(Character chr)
	{
		mountedOnce = true;
		character = chr;
		chr.xDir = xDir;
		chr.rideChaser = this;
		chr.changeState(new InRideChaser(), forceChange: true);
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (ownedByLocalPlayer)
		{
			if (Global.level.isRace() && damage != 2000f && projId != 398)
			{
				damage = 0.25f;
			}
			health -= damage;
			_ = projId == 396;
			if (owner != null && weaponIndex.HasValue && damage > 0)
			{
				damageHistory.Add(new DamageEvent(owner, weaponIndex.Value, projId, envKillOnly: false, Global.time));
			}
			if (health <= 0f)
			{
				int? assisterProjId = null;
				int? assisterWeaponId = null;
				Player killer = null;
				Player assister = null;
				getKillerAndAssister(player, ref killer, ref assister, ref weaponIndex, ref assisterProjId, ref assisterWeaponId);
				creditKill(killer, assister, weaponIndex);
				destroySelf();
				explode();
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		if (character == null)
		{
			return false;
		}
		if (Global.level.isRace() && Global.level.gameMode.setupTime > 0f)
		{
			return false;
		}
		if (!character.isInvulnerable(ignoreRideArmorHide: true))
		{
			return character.player.alliance != damagerAlliance;
		}
		return false;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		if (character == null)
		{
			return false;
		}
		if (character.player.alliance == healerAlliance && health > 0f)
		{
			return health < maxHealth;
		}
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
		if (allowStacking || !(this.healAmount > 0f))
		{
			commonHealLogic(healer, healAmount, health, maxHealth, drawHealText);
			this.healAmount = healAmount;
		}
	}

	private bool canRunEnemyOver()
	{
		return MathF.Abs(deltaPos.x) >= 350f * Global.spf;
	}

	private bool canHurtEnemy()
	{
		return MathF.Abs(deltaPos.x) >= 225f * Global.spf;
	}

	private bool canGetHurtFromCarCrash()
	{
		return speed >= 300f;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (player != null && canRunEnemyOver())
		{
			return new GenericMeleeProj(
				hitWeapon, centerPoint, ProjIds.RideChaserHit,
				player, 4f, 26, 1f,
				owningActor: this
			);
		}
		if (player != null && canHurtEnemy())
		{
			return new GenericMeleeProj(
				hitWeapon, centerPoint, ProjIds.RideChaserHit,
				player, 2f, 0, 1f,
				owningActor: this
			);
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj)
	{
		if (player != null && canRunEnemyOver())
		{
			proj.damager.damage = 4f;
			proj.damager.flinch = 26;
			proj.damager.owner = player;
		}
		else if (player != null && canHurtEnemy())
		{
			proj.damager.damage = 2f;
			proj.damager.flinch = 0;
			proj.damager.owner = player;
		}
		else
		{
			proj.damager.damage = 0f;
		}
	}

	public void creditKill(Player killer, Player assister, int? weaponIndex)
	{
		if (killer != null && killer != player)
		{
			killer.awardScrap();
		}
		if (assister != null && assister != player)
		{
			assister.awardScrap();
		}
		if (ownedByLocalPlayer)
		{
			RPC.creditPlayerKillVehicle.sendRpc(killer, assister, this, weaponIndex);
		}
	}
}
