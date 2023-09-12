using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class Maverick : Actor, IDamagable
{
	public bool isHyperMaverick;

	public float health;

	public float maxHealth;

	public float shieldHealth = 0;

	public float subTankCooldown;

	public const float subTankCooldownMax = 2f;

	public int scannerDamageStacks = 0;

	public float ammo = 32f;

	public float maxAmmo = 32f;

	private float healAmount;

	public float healTime;

	public float weaponHealAmount;

	public float weaponHealTime;

	public bool playHealSound;

	public float width;

	public float height;

	public float time;

	public const float maxWidth = 26f;

	public MaverickState state;

	public Player player;

	public bool changedStateInFrame;

	public float dashSpeed = 1f;

	public float wallKickSpeed;

	public float maxWallKickSpeed = 200f;

	public bool isHeavy;

	public bool hasSuperStomp;

	public bool isTough;

	public int airJumpNum = 0;

	public Dictionary<Type, MaverickStateCooldown> stateCooldowns = new Dictionary<Type, MaverickStateCooldown>();

	public bool canFly;

	public bool canDoubleJump;

	public bool isFlying;

	public bool canClimb;

	public bool canClimbWall;

	public Point? lastMaverickGroundedPos;

	public bool autoExit;

	public float autoExitTime;

	public float strikerTime;

	public int attackDir;

	public SubTank usedSubtank;

	public float netSubtankHealAmount;

	public float invulnTime;

	public MaverickAIBehavior aiBehavior;

	public Actor target;

	public float aiCooldown;

	public float maxAICooldown = 0.5f;

	public string startMoveControl;

	public Weapon weapon;

	public WeaponIds awardWeaponId;

	public WeaponIds weakWeaponId;

	public WeaponIds weakMaverickWeaponId;

	private Input _input;

	public float ammoRechargeTime;

	private float ammoDrainTime;

	//public float grabInvulnTime;

	public bool canUseAirRisingAttacks = false;

	public int commandMode;

	public float tagSwitchTime = 0;

	public float tagSwitchTimeLimit = Int16.MaxValue;

	public bool isInGrabState = false;

	public float cancelCooldown = 0;

	public float? ammoHealMaxOverride = null;

	public bool canHealAmmo = false;

	public bool usesAmmo = false;

	public float grayAmmoLevel = 0;

	public (int icon, int units) barIndexes = (0, 0);


	public Input input { get {
		if (aiBehavior == MaverickAIBehavior.Control && (
				commandMode == (int)MaverickModeId.TagTeam ||
				commandMode == (int)MaverickModeId.Puppeteer && !isPuppeteerTooFar()
			) &&
			maverickCanControl()
		) {
			return player.input;
		}
		return _input;
	}}

	public bool maverickCanControl()
	{
		/*if (this is StingChameleon sc && sc.isCloakTransition())
		{
			return false;
		}*/
		if (this is MorphMothCocoon mmc && (mmc.selfDestructTime > 0f || mmc.isBurned))
		{
			return false;
		}
		if (this is CrystalSnail cs && cs.sprite.name.EndsWith("shell_end"))
		{
			return false;
		}
		return true;
	}

	public bool isPuppeteerTooFar()
	{
		if (player.isSigma && player.isPuppeteer() && player.character != null)
		{
			return getCenterPos().distanceTo(player.character.pos) > 372.5f;
		}
		return false;
	}

	public Maverick(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		MaverickState overrideState = null
	) : base(
		null, pos, netId, ownedByLocalPlayer,
		dontAddToLevel: true
	) {
		this.commandMode = commandModeArg;
		if (commandMode >= 255) {
			throw new Exception("Error, invalid maverick command mode");
		}
		this.player = player;
		base.xDir = xDir;
		spriteToCollider.Add("enter", null);
		spriteToCollider.Add("exit", null);
		Rect idleRect = Global.sprites[getMaverickPrefix() + "_idle"].frames[0].rect;
		width = Math.Min(idleRect.w() - 20f, 26f);
		height = Math.Min(idleRect.h() - 4, 60f);
		if (this is MorphMothCocoon)
		{
			width = 20f;
		}
		if (this is MorphMoth)
		{
			width = 18f;
		}
		if (this is BlizzardBuffalo)
		{
			width = 28f;
		}
		if (this is MagnaCentipede) {
			height = 50;
		}
		height = MathF.Round(height);
		int heightInt = (int)height;
		if (ownedByLocalPlayer)
		{
			zIndex = -1000000L - (long)(heightInt - 50);
			if (zIndex == -1000000)
			{
				zIndex = -2000100L;
			}
		}
		else
		{
			zIndex = -2000000L - (long)(heightInt - 50);
			if (zIndex == -2000000)
			{
				zIndex = -2000100L;
			}
		}
		useFrameProjs = true;
		maxHealth = MathF.Ceiling(player.getMaverickMaxHp(commandMode));
		health = maxHealth;
		if (!player.isStriker()) {
			shieldHealth = player.getShieldlMaxHealth();
		}
		splashable = true;
		if (ownedByLocalPlayer) {
			changeState(overrideState ?? new MEnter(destPos));
		} else {
			changeState(new MNull());
		}
		_input = new Input(isAI: true);
		if (Global.level.gameMode.isTeamMode)
		{
			if (player.alliance == 0)
			{
				addRenderEffect(RenderEffectType.BlueShadow);
			}
			else
			{
				addRenderEffect(RenderEffectType.RedShadow);
			}
		}
		Global.level.addGameObject(this);
		aiBehavior = player.currentMaverickCommand;
	}

	public void rechargeAmmo(float amountPerSecond)
	{
		float ammoRechargeCooldown = 1f / amountPerSecond;
		ammoRechargeTime += Global.spf;
		if (ammoRechargeTime >= ammoRechargeCooldown)
		{
			ammoRechargeTime = 0;
			ammo += 1f;
			if (ammo > maxAmmo)
			{
				ammo = maxAmmo;
			}
		}
	}

	public void drainAmmo(float amountPerSecond)
	{
		float ammoDrainCooldown = 1f / amountPerSecond;
		ammoDrainTime -= Global.spf;
		if (ammoDrainTime <= 0f)
		{
			ammoDrainTime = ammoDrainCooldown;
			ammo -= 1f;
			if (ammo < 0f)
			{
				ammo = 0f;
			}
		}
	}

	public void addHealth(float amount, bool fillSubtank)
	{
		if (commandMode == (int)MaverickModeId.TagTeam) {
			player.character?.addHealth(amount, fillSubtank);
			return;
		}
		if (health >= maxHealth && fillSubtank) {
			player.fillSubtank(amount);
		}
		healAmount += amount;
	}

	public virtual void setHealth(float lastHealth)
	{
		if (commandMode == (int)MaverickModeId.TagTeam) {
			player.health = lastHealth;
			return;
		}
		health = lastHealth;
	}

	public void addFixedAmmo(float amount) {
		weaponHealAmount += amount;
	}

	public void addPercentAmmo(float amount) {
		float ammoHealScale = maxAmmo;
		if (ammoHealMaxOverride != null) {
			ammoHealScale = ammoHealMaxOverride.Value;
		} 
		weaponHealAmount += MathF.Ceiling(ammoHealScale * amount  / 100);
	}

	public void deductAmmo(int v)
	{
		ammo -= v;
		if (ammo < 0f)
		{
			ammo = 0f;
		}
	}

	public override void update()
	{
		base.update();
		if (ctfFlag != null && ctfFlag.ownedByLocalPlayer) {
			ctfFlag.changePos(getCenterPos());
			if (!canPickupFlag()) {
				ctfFlag.dropFlag();
				player.character.dropFlagCooldown = 1;
			}
		}
		Helpers.decrementTime(ref invulnTime);
		Helpers.decrementTime(ref subTankCooldown);
		//Helpers.decrementTime(ref grabInvulnTime);
		Helpers.decrementTime(ref cancelCooldown);
		if (grounded) {
			airJumpNum = 0;
		}

		if (commandMode == (int)MaverickModeId.TagTeam && ownedByLocalPlayer) {
			tagUpdate();
		}

		if (wallKickSpeed != 0) {
			move(new Point(wallKickSpeed, 0f));

			if (MathF.Abs(wallKickSpeed) < 25) {
				wallKickSpeed = 0;
			} else {
				wallKickSpeed -= (float)MathF.Sign(wallKickSpeed) * 25f;
			}
		}
		if (ammo >= maxAmmo)
		{
			weaponHealAmount = 0f;
		}
		if (grounded) {
			lastMaverickGroundedPos = pos;
		}
		if (canFly) {
			if (grounded) {
				ammo += Global.spf * 10f;
			} else if (!isFlying) {
				ammo += Global.spf * 2.5f;
			}
			if (ammo > maxAmmo) {
				ammo = maxAmmo;
			}
		}
		if (weaponHealAmount > 0f && health > 0f)
		{
			weaponHealTime += Global.spf;
			if ((double)weaponHealTime > 0.05)
			{
				weaponHealTime = 0f;
				weaponHealAmount -= 1f;
				ammo = Helpers.clampMax(ammo + 1f, maxAmmo);
				if (ammo >= maxAmmo)
				{
					weaponHealTime = 0f;
					weaponHealAmount = 0f;
				}
				playSound("heal", forcePlay: true);
			}
		}
		time += Global.spf;
		if (health >= maxHealth)
		{
			healAmount = 0f;
			usedSubtank = null;
		}
		if (healAmount > 0f && health > 0f)
		{
			healTime += Global.spf;
			if ((double)healTime > 0.05)
			{
				healTime = 0f;
				healAmount -= 1f;
				if (usedSubtank != null)
				{
					usedSubtank.health -= 1f;
				}
				health = Helpers.clampMax(health + 1f, maxHealth);
				if (player == Global.level.mainPlayer || playHealSound)
				{
					playSound("heal", forcePlay: true, sendRpc: true);
				}
			}
		}
		if (usedSubtank != null && usedSubtank.health <= 0f)
		{
			usedSubtank = null;
		}
		updateProjectileCooldown();
		foreach (Type key in stateCooldowns.Keys)
		{
			Helpers.decrementTime(ref stateCooldowns[key].cooldown);
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (pos.y > Global.level.killY && !(state is MEnter) && !(state is MExit))
		{
			incPos(new Point(0f, 50f));
			applyDamage(null, null, 2000f, null);
		}
		if (autoExit) {
			autoExitTime += Global.spf;
			if (!(state is MExit)) {
				changeState(new MExit(pos, isRecall: true));
			}
		}
		else if (aiBehavior != MaverickAIBehavior.Control && commandMode != (int)MaverickModeId.TagTeam)
		{
			aiUpdate();
		}
		if (player == null)
		{
			return;
		}
		if (player.isStriker())
		{
			strikerTime += Global.spf;
			if (strikerTime > 3f)
			{
				if (this is WireSponge || this is ToxicSeahorse)
				{
					if (state is MIdle)
					{
						changeState(new MExit(pos, isRecall: true));
					}
				}
				else if (!(state is MExit))
				{
					changeState(new MExit(pos, isRecall: true));
				}
			}
		}
		state.update();
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		Collider myCollider = other.myCollider;
		if (myCollider == null || myCollider.flag != 0)
		{
			Collider myCollider2 = other.myCollider;
			if ((myCollider2 == null || myCollider2.flag != 3) && other.gameObject is KillZone killZone && (killZone.killInvuln || !(this is StingChameleon sc) || !sc.isInvisible) && !(state is MEnter) && !(state is MExit))
			{
				killZone.applyDamage(this);
			}
		}
	}

	public override Point getCenterPos()
	{
		return pos.addxy(0f, (0f - height) / 2f);
	}

	public int getMaverickKillFeedIndex()
	{
		if (this is ChillPenguin)
		{
			return 93;
		}
		if (this is SparkMandrill)
		{
			return 94;
		}
		if (this is ArmoredArmadillo)
		{
			return 95;
		}
		if (this is LaunchOctopus)
		{
			return 96;
		}
		if (this is BoomerKuwanger)
		{
			return 97;
		}
		if (this is StingChameleon)
		{
			return 98;
		}
		if (this is StormEagle)
		{
			return 99;
		}
		if (this is FlameMammoth)
		{
			return 100;
		}
		if (this is Velguarder)
		{
			return 101;
		}
		if (this is WireSponge)
		{
			return 141;
		}
		if (this is WheelGator)
		{
			return 142;
		}
		if (this is BubbleCrab)
		{
			return 143;
		}
		if (this is FlameStag)
		{
			return 144;
		}
		if (this is MorphMothCocoon)
		{
			return 145;
		}
		if (this is MorphMoth)
		{
			return 146;
		}
		if (this is MagnaCentipede)
		{
			return 147;
		}
		if (this is CrystalSnail)
		{
			return 148;
		}
		if (this is OverdriveOstrich)
		{
			return 149;
		}
		if (this is FakeZero)
		{
			return 150;
		}
		if (this is BlizzardBuffalo)
		{
			return 151;
		}
		if (this is ToxicSeahorse)
		{
			return 152;
		}
		if (this is TunnelRhino)
		{
			return 153;
		}
		if (this is VoltCatfish)
		{
			return 154;
		}
		if (this is CrushCrawfish)
		{
			return 155;
		}
		if (this is NeonTiger)
		{
			return 156;
		}
		if (this is GravityBeetle)
		{
			return 157;
		}
		if (this is BlastHornet)
		{
			return 158;
		}
		if (this is DrDoppler)
		{
			return 159;
		}
		return 0;
	}

	public virtual void aiUpdate()
	{
		input.keyPressed.Clear();
		input.keyHeld.Clear();
		Helpers.decrementTime(ref aiCooldown);
		bool isSummonerOrStrikerDoppler = (player.isSummoner() || player.isStriker()) && this is DrDoppler;
		bool isSummonerCocoon = player.isSummoner() && this is MorphMothCocoon;
		bool isSummonerMoth = player.isSummoner() && this is MorphMoth;
		bool isStrikerCocoon = player.isStriker() && this is MorphMothCocoon;
		Actor healTarget = null;
		MorphMothCocoon mmc = this as MorphMothCocoon;
		DrDoppler doppler = this as DrDoppler;
		if (isSummonerOrStrikerDoppler)
		{
			if (Global.level.raycast(getCenterPos(), getCenterPos().addxy(xDir * 100, 0f), new List<Type> { typeof(Character) })?.gameObject is Character chr2 && chr2.player.alliance == player.alliance)
			{
				target = chr2;
				doppler.ballType = 1;
			}
			else
			{
				target = Global.level.getClosestTarget(getCenterPos(), player.alliance, checkWalls: true, null, isRequesterAI: true);
				doppler.ballType = 0;
			}
		}
		else if (isStrikerCocoon)
		{
			target = MorphMothCocoon.getHealTarget(this);
		}
		else
		{
			Point searchPos = getCenterPos();
			if (mmc != null) {
				searchPos = pos.addxy(0, -10);
			}
			target = Global.level.getClosestTarget(
				searchPos,
				player.alliance,
				checkWalls: true,
				null,
				isRequesterAI: true
			);
		}
		if (isSummonerCocoon || isSummonerMoth) {
			healTarget = MorphMothCocoon.getHealTarget(this);
			if (target == null || target.pos.distanceTo(pos) >= 90) {
				target = healTarget;
			}
		}

		bool isAIState = state is MIdle || state is MRun || state.canAiAttack;
		if (canFly)
		{
			isAIState = isAIState || state is MFly;
		}
		if (target != null && (isAIState || state is MShoot))
		{
			turnToPos(target.getCenterPos());
		}
		bool doStartMoveControlIfNoTarget = !string.IsNullOrEmpty(startMoveControl);
		/*
		if (doStartMoveControlIfNoTarget && target == null && startMoveControl == "shoot") {
			doStartMoveControlIfNoTarget = false;
		}
		*/
		if ((target != null || doStartMoveControlIfNoTarget) && isAIState && (!player.isPuppeteer() || isHyperMaverick))
		{
			if (grounded && isSummonerMoth && healTarget != null) {
				(this as MorphMoth).changeForm();
				return;
			}
			else if (isSummonerCocoon) {
				if (healTarget != null) {
					mmc.changeState(new MorphMCSpinState());
				} else if (target.pos.distanceTo(pos) >= 75) {
					mmc.changeForm();
					return;
				}
			}
			else
			{
				if (aiCooldown > 0f || !isAIState) {
					return;
				}
				MaverickState mState = null;

				if (commandMode == (int)MaverickModeId.Summoner) {
					mState = getRandomAttackState();
				}
				if (isSummonerOrStrikerDoppler && doppler.ballType == 1 && Helpers.randomRange(0, 1) == 1)
				{
					mState = summonerStates()[0];
				}
				else if (!string.IsNullOrEmpty(startMoveControl))
				{
					MaverickState[] aiAttackStateArray = summonerStates();
					int mIndex = 0;
					if (startMoveControl == "S") {
						mIndex = 0;
					} else if (startMoveControl == "LR") {
						mIndex = 1;
					} else if (startMoveControl == "U") {
						mIndex = 2;
					} else if (startMoveControl == "D") {
						mIndex = 3;
					}
					mState = aiAttackStateArray[mIndex];
					startMoveControl = null;
				}
				if (mState != null)
				{
					changeState(mState);
				}
			}
		}
		else if (aiBehavior == MaverickAIBehavior.Follow && (!player.isStriker() || isHyperMaverick))
		{
			Character chr = player.character;
			if (chr == null)
			{
				return;
			}
			float dist = chr.pos.x - pos.x;
			float assignedDist = 40f;

			if (isHyperMaverick) {
				player.hyperMaverickCount++;
				assignedDist = (1 + player.hyperMaverickCount) * 20;

				if (player.isSummoner() || player.isPuppeteer()) {
					foreach (Weapon weapon in player.weapons) {
						if (weapon is MaverickWeapon mw && mw.maverick != null) {
							assignedDist += 40;
						}
					}
				}
			} else {
			for (int i = 0; i < player.mavericks.Count; i++)
			{
				if (player.mavericks[i] == this)
				{
					assignedDist = 40 * (i + 1);
				}
			}
			}

			if (MathF.Abs(dist) > assignedDist)
			{
				if (dist < 0f)
				{
					press("left");
				}
				else
				{
					press("right");
				}
				if (Global.level.getTriggerList(this, 0f, 0f, null, typeof(JumpZone)).Count > 0)
				{
					press("jump");
				}
			}
		}
		else
		{
			if (aiBehavior != MaverickAIBehavior.Attack)
			{
				return;
			}
			float raycastDist = width / 2f + 5f;
			if (Global.level.raycastAll(getCenterPos(), getCenterPos().addxy((float)attackDir * raycastDist, 0f), new List<Type> { typeof(Wall) }).Count == 0)
			{
				if (attackDir < 0)
				{
					press("left");
				}
				else
				{
					press("right");
				}
			}
			if (Global.level.getTriggerList(this, 0f, 0f, null, typeof(JumpZone)).Count > 0)
			{
				press("jump");
			}
		}
	}

	public bool shootPressed()
	{
		if (input.isPressed("shoot", player) && player.weapon is MaverickWeapon mw)
		{
			return mw.maverick == this;
		}
		return false;
	}

	public bool specialPressed()
	{
		if (input.isPressed("special1", player) && player.weapon is MaverickWeapon mw)
		{
			return mw.maverick == this;
		}
		return false;
	}

	private void press(string inputMapping)
	{
		string keyboard = "keyboard";
		int? control = Control.controllerNameToMapping[keyboard].GetValueOrDefault(inputMapping);
		if (control.HasValue)
		{
			Keyboard.Key key = (Keyboard.Key)control.Value;
			input.keyPressed[key] = !input.keyHeld.ContainsKey(key) || !input.keyHeld[key];
			input.keyHeld[key] = true;
		}
	}

	public virtual string getMaverickPrefix()
	{
		return "";
	}

	public virtual MaverickState getRandomAttackState()
	{
		return null;
	}

	public virtual MaverickState[] aiAttackStates()
	{
		return new MaverickState[0];
	}

	public virtual MaverickState[] summonerStates() {
		return new MaverickState[0];
	}

	public override Collider getTerrainCollider() {
		float hSize = Math.Min(height, 30);
		float wSize = width;
		Rect? physicsRect = physicsCollider?.shape.getRect();
		if (physicsRect != null) {
			hSize = Math.Min(hSize, physicsRect.Value.h());
		} else {
			return null;
		}

		if (reversedGravity && this is MagnaCentipede) {
			return new Collider(
				new Rect(0f, 0f, wSize, hSize).getPoints(),
				false, this, false, false,
				HitboxFlag.Hurtbox, new Point(0f, -50 + hSize)
			);
		}
		return new Collider(
			new Rect(0f, 0f, wSize, hSize).getPoints(),
			false, this, false, false,
			HitboxFlag.Hurtbox, new Point(0f, 0f)
		);
	}

	public override Collider getGlobalCollider() {
		if (this is MagnaCentipede) {
			if (sprite.name.Contains("teleport_out") || sprite.name.Contains("gravity_shift")) {
				return new Collider( 
					new Rect(0f, 0f, width, 50).getPoints(),
					isTrigger: false, this, isClimbable: false,
					isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0)
				);
			}
			else if (reversedGravity && this is MagnaCentipede) {
				return new Collider( 
					new Rect(0f, 0f, width, height).getPoints(),
					isTrigger: false, this, isClimbable: false,
					isStatic: false, HitboxFlag.Hurtbox, new Point(0f, -50 + height)
				);
			}
		}
		return new Collider(
			new Rect(0f, 0f, width, height).getPoints(),
			isTrigger: false, this, isClimbable: false,
			isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f)
		);
	}

	public Collider getDashCollider(float widthPercent = 1f, float heightPercent = 0.75f)
	{
		return new Collider(new Rect(0f, 0f, width * widthPercent, height * heightPercent).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public bool isAttacking()
	{
		return sprite.name.Contains("attack");
	}

	public override Dictionary<int, Func<Projectile>> getGlobalProjs()
	{
		Dictionary<int, Func<Projectile>> retProjs = new Dictionary<int, Func<Projectile>>();
		/*
		if (base.globalCollider != null && Global.level.is1v1() && player.maverick1v1.HasValue && (sprite.name.Contains("_jump") || sprite.name.Contains("_fall")))
		{
			retProjs[393] = delegate
			{
				Point point = base.globalCollider.shape.getRect().center();
				float value = 3f;
				int value2 = 0;
				return new GenericMeleeProj(weapon, point, ProjIds.MaverickContactDamage, player, value, value2, 0.5f, owningActor: this)
				{
					globalCollider = base.globalCollider.clone()
				};
			};
		}
		*/
		return retProjs;
	}

	public void maxOutAllCooldowns(float maxAllowedCooldown)
	{
		foreach (MaverickStateCooldown stateCooldown in stateCooldowns.Values)
		{
			if (stateCooldown.isGlobal)
			{
				stateCooldown.cooldown = Math.Min(stateCooldown.maxCooldown, maxAllowedCooldown);
			}
		}
	}

	public void changeState(MaverickState newState, bool ignoreCooldown = false)
	{
		if ((state != null && newState != null && !newState.canEnterSelf && state.GetType() == newState.GetType()) || newState == null || state is MDie || !newState.canEnter(this))
		{
			return;
		}
		MaverickStateCooldown oldStateCooldown = ((state == null) ? null : stateCooldowns.GetValueOrDefault(state.GetType()));
		MaverickStateCooldown newStateCooldown = stateCooldowns.GetValueOrDefault(newState.GetType());
		if (newStateCooldown != null && !ignoreCooldown && newStateCooldown.cooldown > 0f)
		{
			return;
		}
		changedStateInFrame = true;
		newState.maverick = this;
		changeSpriteFromName(newState.sprite, resetFrame: true);
		MaverickState oldState = state;
		if (oldState != null)
		{
			oldState.onExit(newState);
			if (oldStateCooldown != null && oldStateCooldown.maxCooldown >= 0 && !oldStateCooldown.startOnEnter)
			{
				oldStateCooldown.cooldown = oldStateCooldown.maxCooldown;
				if (oldStateCooldown.isGlobal)
				{
					maxOutAllCooldowns(oldStateCooldown.maxCooldown);
				}
			}
		}
		state = newState;
		newState.onEnter(oldState);
		if (newStateCooldown != null && newStateCooldown.maxCooldown >= 0 && newStateCooldown.startOnEnter)
		{
			newStateCooldown.cooldown = newStateCooldown.maxCooldown;
			if (newStateCooldown.isGlobal)
			{
				maxOutAllCooldowns(newStateCooldown.maxCooldown);
			}
		}
	}

	public void changeSpriteFromName(string spriteBaseName, bool resetFrame)
	{
		string spriteName = getMaverickPrefix() + "_" + spriteBaseName;
		if (this is BoomerKuwanger bk && bk.bald)
		{
			string newSpriteName4 = getMaverickPrefix() + "_bald_" + spriteBaseName;
			if (Global.sprites.ContainsKey(newSpriteName4))
			{
				spriteName = newSpriteName4;
			}
		}
		else if (this is ArmoredArmadillo aa && aa.noArmor)
		{
			string newSpriteName3 = getMaverickPrefix() + "_na_" + spriteBaseName;
			if (Global.sprites.ContainsKey(newSpriteName3))
			{
				spriteName = newSpriteName3;
			}
		}
		else if (this is MagnaCentipede ms && ms.noTail)
		{
			string newSpriteName2 = getMaverickPrefix() + "_notail_" + spriteBaseName;
			if (Global.sprites.ContainsKey(newSpriteName2))
			{
				spriteName = newSpriteName2;
			}
		}
		else if (this is CrystalSnail cs && cs.noShell)
		{
			string newSpriteName = getMaverickPrefix() + "_noshell_" + spriteBaseName;
			if (Global.sprites.ContainsKey(newSpriteName))
			{
				spriteName = newSpriteName;
			}
		}
		changeSprite(spriteName, resetFrame);
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId) {
		if (this is CrystalSnail snail && snail.isShieldGuard && damage < 100) {
			ammo -= damage;
			subTankCooldown = subTankCooldownMax;
			if (ammo <= 0) {
				ammo = 0;
				changeState(new CSnailWeaknessState(wasMagnetMine: false));
				snail.ammoTime = 1.5f;
			}
			return;
		}
		if (damage > 0 && damage <= 100 && this is FakeZero fz && fz.state is FakeZeroGuardState) {
			ammo += damage;
			if (ammo > 32f) {
				ammo = 32f;
			}
			damage *= 0.5f;

			damage = MathF.Ceiling(damage - 1);
			if (damage < 0) {
				ammo += 1;
				return;
			}
		}
		if (commandMode == (int)MaverickModeId.TagTeam && player.character != null) {
			if (player.health <= 0) {
				return;
			}
			if (damage >= 1000 && player.currentMaverick != this) {
				if (state is not MExit) { changeState(new MExit(pos, true), true); }
				return;
			}
			player.character.applyDamage(owner, weaponIndex, damage, projId);
			shieldHealth = player.shieldHealth;
			health = player.health;
		} else {
			// Damage happens here.
			if (shieldHealth > 0) {
				shieldHealth -= damage;
				if (shieldHealth < 0) {
					health += shieldHealth;
					shieldHealth = 0;
				}
			} else {
				health -= damage;
			}
		}
		if (owner != null && weaponIndex.HasValue && damage > 0)
		{
			damageHistory.Add(new DamageEvent(owner, weaponIndex.Value, projId, envKillOnly: false, Global.time));
		}
		if (ownedByLocalPlayer && damage > 0f && owner != null) {
			netOwner.delaySubtank();
			addDamageTextHelper(owner, damage, maxHealth, sendRpc: true);
		}
		if (health <= 0f && ownedByLocalPlayer)
		{
			health = 0f;
			if (commandMode == (int)MaverickModeId.Striker) {
				if (state is not MExit) {
					changeState(new MExit(pos, true));
				}
			}
			else if (state is not MDie) {
				changeState(new MDie(damage == 2000f, commandMode == (int)MaverickModeId.TagTeam));
				if (commandMode != (int)MaverickModeId.Puppeteer && commandMode != (int)MaverickModeId.Summoner) {
					return;
				}
				int? assisterProjId = null;
				int? assisterWeaponId = null;
				Player killer = null;
				Player assister = null;
				getKillerAndAssister(
					player, ref killer, ref assister, ref weaponIndex,
					ref assisterProjId, ref assisterWeaponId
				);
				creditMaverickKill(0, player, this, killer, assister, weaponIndex);
			}
		}
	}

	public static void creditMaverickKill(
		int type, Player ownPlayer, Maverick maverick,
		Player killer, Player assister,
		int? weaponIndex
	) {
		if (killer != null && killer != ownPlayer) {
			killer.maverickKills++;
			killer.awardScrap();
			if (killer.maverickKills >= 4) {
				killer.addAssist();
				killer.maverickKills = 0;
			}
			if ((Global.level.gameMode is TeamDeathMatch || Global.level.isRaidBossMode()) && Global.isHost) {
				if (killer.alliance == 0) {
					Global.level.gameMode.bluePoints++;
				}
				if (killer.alliance == 1) {
					Global.level.gameMode.redPoints++;
				}
				Global.level.gameMode.syncTeamScores();
			}
			if (type == 0 && maverick != null) {
				maverick.awardXWeapon(killer);
			}
			killer.onKillEffects();
		}
		if (assister != null && assister != ownPlayer) {
			assister.maverickKills++;
			if (assister.maverickKills >= 4) {
				assister.addAssist();
				assister.maverickKills = 0;
			}
			assister.awardScrap();
			if (type == 0 && maverick != null) {
				maverick.awardXWeapon(assister);
			}
			assister.onKillEffects();
		}
		if (type == 0 && maverick != null) {
			int maverickKillFeedIndex = maverick.getMaverickKillFeedIndex();
			Global.level.gameMode.addKillFeedEntry(
				new KillFeedEntry(killer, assister, ownPlayer, weaponIndex, maverickKillFeedIndex)
			);
		}
		if (ownPlayer.ownedByLocalPlayer) {
			RPC.creditPlayerKillMaverick.sendRpc(killer, assister, maverick.player, maverick, type, weaponIndex);
		}
	}

	public void awardXWeapon(Player player)
	{
		if (!player.isX || player.isDisguisedAxl)
		{
			return;
		}
		Weapon weaponToAdd = null;
		if (awardWeaponId == WeaponIds.ShotgunIce)
		{
			weaponToAdd = new ShotgunIce();
		}
		if (awardWeaponId == WeaponIds.ElectricSpark)
		{
			weaponToAdd = new ElectricSpark();
		}
		if (awardWeaponId == WeaponIds.RollingShield)
		{
			weaponToAdd = new RollingShield();
		}
		if (awardWeaponId == WeaponIds.Torpedo)
		{
			weaponToAdd = new Torpedo();
		}
		if (awardWeaponId == WeaponIds.Boomerang)
		{
			weaponToAdd = new Boomerang();
		}
		if (awardWeaponId == WeaponIds.Sting)
		{
			weaponToAdd = new Sting();
		}
		if (awardWeaponId == WeaponIds.Tornado)
		{
			weaponToAdd = new Tornado();
		}
		if (awardWeaponId == WeaponIds.FireWave)
		{
			weaponToAdd = new FireWave();
		}
		if (awardWeaponId == WeaponIds.CrystalHunter)
		{
			weaponToAdd = new CrystalHunter();
		}
		if (awardWeaponId == WeaponIds.BubbleSplash)
		{
			weaponToAdd = new BubbleSplash();
		}
		if (awardWeaponId == WeaponIds.SilkShot)
		{
			weaponToAdd = new SilkShot();
		}
		if (awardWeaponId == WeaponIds.SpinWheel)
		{
			weaponToAdd = new SpinWheel();
		}
		if (awardWeaponId == WeaponIds.SonicSlicer)
		{
			weaponToAdd = new SonicSlicer();
		}
		if (awardWeaponId == WeaponIds.StrikeChain)
		{
			weaponToAdd = new StrikeChain();
		}
		if (awardWeaponId == WeaponIds.MagnetMine)
		{
			weaponToAdd = new MagnetMine();
		}
		if (awardWeaponId == WeaponIds.SpeedBurner)
		{
			weaponToAdd = new SpeedBurner(player);
		}
		if (awardWeaponId == WeaponIds.AcidBurst)
		{
			weaponToAdd = new AcidBurst();
		}
		if (awardWeaponId == WeaponIds.ParasiticBomb)
		{
			weaponToAdd = new ParasiticBomb();
		}
		if (awardWeaponId == WeaponIds.TriadThunder)
		{
			weaponToAdd = new TriadThunder();
		}
		if (awardWeaponId == WeaponIds.SpinningBlade)
		{
			weaponToAdd = new SpinningBlade();
		}
		if (awardWeaponId == WeaponIds.RaySplasher)
		{
			weaponToAdd = new RaySplasher();
		}
		if (awardWeaponId == WeaponIds.GravityWell)
		{
			weaponToAdd = new GravityWell();
		}
		if (awardWeaponId == WeaponIds.FrostShield)
		{
			weaponToAdd = new FrostShield();
		}
		if (awardWeaponId == WeaponIds.TunnelFang)
		{
			weaponToAdd = new TunnelFang();
		}
		if (weaponToAdd != null)
		{
			weaponToAdd.isTemp = true;
			player.weapons.RemoveAll(wp => wp.isTemp);

			Weapon matchingW = player.weapons.FirstOrDefault((Weapon w) => w.index == weaponToAdd.index);
			if (matchingW != null)
			{
				matchingW.ammo = matchingW.maxAmmo;
			}
			else if (player.weapons.Count >= 3 && player.weapons.Count < 9)
			{
				player.weapons.Insert(3, weaponToAdd);
			}
		}
	}

	public bool checkWeakness(
		Actor damagingActor, WeaponIds weaponId, ProjIds projId, out MaverickState newState, Player damageOwner
	) {
		newState = null;
		bool isAttackerMaverick = damageOwner?.isSigma == true;
		if (player.maverick1v1.HasValue && isAttackerMaverick)
		{
			return false;
		}
		if ((weaponId == WeaponIds.FireWave || projId == ProjIds.FlameMFireball || projId == ProjIds.FlameMOilFire) && this is ChillPenguin)
		{
			newState = new ChillPBurnState();
			return true;
		}
		if ((weaponId == WeaponIds.ShotgunIce || projId == ProjIds.ChillPIceShot || projId == ProjIds.ChillPIceBlow || projId == ProjIds.ChillPIcePenguin) && this is SparkMandrill)
		{
			newState = new SparkMFrozenState();
			return true;
		}
		if ((weaponId == WeaponIds.ElectricSpark || projId == ProjIds.SparkMSpark) && this is ArmoredArmadillo aa) {
			int hurtDir = -xDir;
			if (damagingActor != null) {
				if (Damager.hitFromFront(this, damagingActor, damageOwner, (int)projId)) {
					hurtDir = -xDir;
				} else {
					hurtDir = xDir;
				}
			}
			newState = new ArmoredAZappedState(hurtDir);

			return true;
		}
		if ((weaponId == WeaponIds.RollingShield || projId == ProjIds.ArmoredARoll || projId == ProjIds.ArmoredAProj || projId == ProjIds.ArmoredAChargeRelease ) && this is LaunchOctopus)
		{
			return true;
		}
		if ((weaponId == WeaponIds.Torpedo || projId == ProjIds.LaunchOMissle || projId == ProjIds.LaunchOTorpedo) && this is BoomerKuwanger)
		{
			return true;
		}
		if ((weaponId == WeaponIds.Boomerang || projId == ProjIds.BoomerKBoomerang) && this is StingChameleon sc)
		{
			if (sc.isInvisible && sc.ownedByLocalPlayer) {
				sc.decloak();
			}
			return true;
		}
		if ((weaponId == WeaponIds.Sting || projId == ProjIds.StingCSting) && this is StormEagle)
		{
			return true;
		}
		if ((weaponId == WeaponIds.Tornado || projId == ProjIds.StormETornado) && this is FlameMammoth)
		{
			return true;
		}
		if ((weaponId == WeaponIds.ShotgunIce || projId == ProjIds.ChillPIceShot || projId == ProjIds.ChillPIceBlow || projId == ProjIds.ChillPIcePenguin) && this is Velguarder)
		{
			return true;
		}
		if ((weaponId == WeaponIds.SonicSlicer || projId == ProjIds.OverdriveOSonicSlicer || projId == ProjIds.OverdriveOSonicSlicerUp) && this is WireSponge)
		{
			return true;
		}
		if ((weaponId == WeaponIds.StrikeChain || projId == ProjIds.WSpongeChain || projId == ProjIds.WSpongeUpChain) && this is WheelGator)
		{
			return true;
		}
		if ((weaponId == WeaponIds.SpinWheel || projId == ProjIds.WheelGSpinWheel) && this is BubbleCrab)
		{
			return true;
		}
		if ((weaponId == WeaponIds.BubbleSplash || projId == ProjIds.BCrabBubbleSplash) && this is FlameStag)
		{
			return true;
		}
		if ((weaponId == WeaponIds.SpeedBurner || projId == ProjIds.FStagFireball || projId == ProjIds.FStagDash || projId == ProjIds.FStagDashCharge || projId == ProjIds.FStagDashTrail) && this is MorphMothCocoon mmc)
		{
			if (ownedByLocalPlayer) {
				newState = mmc.burn();
			}
			return true;
		}
		if ((weaponId == WeaponIds.SpeedBurner || projId == ProjIds.FStagFireball || projId == ProjIds.FStagDash || projId == ProjIds.FStagDashCharge || projId == ProjIds.FStagDashTrail) && this is MorphMoth)
		{
			return true;
		}
		if ((weaponId == WeaponIds.SilkShot || projId == ProjIds.MorphMCScrap || projId == ProjIds.MorphMBeam) && this is MagnaCentipede ms)
		{
			/*if (ownedByLocalPlayer && !ms.noTail) {
				ms.removeTail();
			}*/
			return true;
		}
		if ((weaponId == WeaponIds.MagnetMine || projId == ProjIds.MagnaCMagnetMine) && this is CrystalSnail cs)
		{
			if (ownedByLocalPlayer && !cs.noShell) {
				newState = new CSnailWeaknessState(wasMagnetMine: true);
				cs.ammoTime = 1.5f;
			}
			return true;
		}
		if ((weaponId == WeaponIds.CrystalHunter || projId == ProjIds.CSnailCrystalHunter) && this is OverdriveOstrich)
		{
			newState = new OverdriveOCrystalizedState();
			return true;
		}
		if ((weaponId == WeaponIds.SpeedBurner || projId == ProjIds.FStagFireball || projId == ProjIds.FStagDash || projId == ProjIds.FStagDashCharge || projId == ProjIds.FStagDashTrail) && this is FakeZero)
		{
			return true;
		}
		if ((weaponId == WeaponIds.ParasiticBomb || projId == ProjIds.BHornetBee || projId == ProjIds.BHornetHomingBee) && this is BlizzardBuffalo)
		{
			return true;
		}
		if ((weaponId == WeaponIds.FrostShield || projId == ProjIds.BBuffaloIceProj || projId == ProjIds.BBuffaloIceProjGround) && this is ToxicSeahorse)
		{
			return true;
		}
		if ((weaponId == WeaponIds.AcidBurst || projId == ProjIds.TSeahorseAcid1 || projId == ProjIds.TSeahorseAcid2) && this is TunnelRhino)
		{
			return true;
		}
		if ((weaponId == WeaponIds.TunnelFang || projId == ProjIds.TunnelRTornadoFang || projId == ProjIds.TunnelRTornadoFang2 || projId == ProjIds.TunnelRTornadoFangDiag) && this is VoltCatfish)
		{
			return true;
		}
		if ((weaponId == WeaponIds.TriadThunder || projId == ProjIds.VoltCBall || projId == ProjIds.VoltCTriadThunder || projId == ProjIds.VoltCUpBeam || projId == ProjIds.VoltCUpBeam2) && this is CrushCrawfish)
		{
			return true;
		}
		if ((weaponId == WeaponIds.SpinningBlade || projId == ProjIds.CrushCArmProj) && this is NeonTiger)
		{
			return true;
		}
		if ((weaponId == WeaponIds.RaySplasher || projId == ProjIds.NeonTRaySplasher) && this is GravityBeetle)
		{
			return true;
		}
		if ((weaponId == WeaponIds.GravityWell || projId == ProjIds.GBeetleGravityWell || projId == ProjIds.GBeetleBall) && this is BlastHornet)
		{
			return true;
		}
		if ((weaponId == WeaponIds.AcidBurst || projId == ProjIds.TSeahorseAcid1 || projId == ProjIds.TSeahorseAcid2) && this is DrDoppler)
		{
			return true;
		}
		return false;
	}

	public bool canBeGrabbed(int enemyId, int grabId) {
		if (commandMode == (int)MaverickModeId.Puppeteer) {
			return false;
		}
		if (grabHitCooldown.GetValueOrDefault(enemyId + "_" + grabId) > 0f ||
            Global.level.gameMode.setupTime > 0f ||
            canBeDamaged(-100, null, null)
		) {
			return false;
		}
		return true;
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId) {
		if (Global.level.isRace()) {
			return false;
		}
		if (this is BoomerKuwanger bk && bk.sprite.name.Contains("teleport")) {
			return false;
		}
		if (this is StingChameleon sc && sc.isInvisible && !Damager.isBoomerang(projId)) {
			return false;
		}
		if (this is MorphMothCocoon mmc && mmc.selfDestructTime > 0f) {
			return false;
		}
		if (sprite.name.EndsWith("enter") ||
			commandMode != (int)MaverickModeId.TagTeam && sprite.name.EndsWith("exit")
		) {
			return false;
		}
		if (this is MagnaCentipede ms && ms.sprite.name.Contains("teleport")) {
			return false;
		}
		if (this is ToxicSeahorse ts && ts.sprite.name.Contains("teleport")) {
			return false;
		}
		if (sprite.name == "drdoppler_uncoat") {
			return false;
		}
		if (invulnTime > 0f) {
			return false;
		}
		return damagerAlliance != player.alliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		if (sprite.name == "armoreda_charge"
			|| sprite.name == "armoreda_release"
			|| sprite.name == "drdoppler_dash_charge"
			//|| sprite.name.Contains("_shell")
			|| (this is WheelGator wg && wg.damageEaten > 0)
		) {
			return true;
		}
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		if (healerAlliance == player.alliance && health > 0f)
		{
			return health < maxHealth;
		}
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
		if (commandMode == (int)MaverickModeId.TagTeam) {
			if (player.character == null || (!allowStacking && player.character?.healAmount > 0f)) {
				return;
			}
			commonHealLogic(healer, healAmount, health, maxHealth, drawHealText);
			player.character?.heal(healer, healAmount, allowStacking, false);
			return;
		}
		if (allowStacking || !(this.healAmount > 0f))
		{
			if (health < maxHealth)
			{
				playHealSound = true;
			}
			commonHealLogic(healer, healAmount, health, maxHealth, drawHealText);
			this.healAmount = healAmount;
		}
	}

	public virtual float getAirSpeed()
	{
		return 1f;
	}

	public virtual float getDashSpeed()
	{
		return dashSpeed;
	}

	public virtual float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 120;
	}

	public virtual float getJumpPower()
	{
		return Physics.JumpPower;
	}

	public bool canDash()
	{
		return !isAttacking();
	}

	public float getLabelOffY()
	{
		if (this is MorphMothCocoon && state is MorphMCHangState)
		{
			return height * 0.5f;
		}
		if (this is BlastHornet)
		{
			return 60f;
		}
		return height;
	}

	public void drawHealthBar()
	{
		float healthBarInnerWidth = 30f;
		Color color = default(Color);
		float healthPct = health / maxHealth;
		float width = Helpers.clampMax(MathF.Ceiling(healthBarInnerWidth * healthPct), healthBarInnerWidth);
		float shieldWidth = ((shieldHealth / maxHealth) * healthBarInnerWidth);
		if ((double)healthPct > 0.66)
		{
			color = new Color(64, 255, 64);
		}
		else if ((double)healthPct <= 0.66 && (double)healthPct >= 0.33)
		{
			color = new Color(255, 216, 64);
		}
		else if ((double)healthPct < 0.33)
		{
			color = new Color(255, 64, 64);
		}
		float botY = pos.y + currentLabelY;
		DrawWrappers.DrawRect(pos.x - 16f, botY - 5f, pos.x + 16f, botY, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
		DrawWrappers.DrawRect(pos.x - 15f, botY - 4f, pos.x - 15f + width, botY - 1f, filled: true, color, 0f, 999999L);
		deductLabelY(6f);
		if (shieldHealth > 0) {
			var shieldColor = new Color(128, 128, 255);
			DrawWrappers.DrawRect(pos.x - 15f, botY - 4f, pos.x - 15f + shieldWidth, botY - 1f, filled: true, shieldColor, 0f, 999999L);
		}
	}

	public void drawName(string overrideName = "", Color? overrideColor = null, Color? overrideTextColor = null)
	{
		string playerName = player.name;
		Color playerColor = Helpers.DarkBlue;
		if (Global.level.gameMode.isTeamMode)
		{
			playerColor = ((player.alliance == 0) ? Helpers.DarkBlue : Helpers.DarkRed);
		}
		if (!string.IsNullOrEmpty(overrideName))
		{
			playerName = overrideName;
		}
		if (overrideColor.HasValue)
		{
			playerColor = overrideColor.Value;
		}
		float textPosX = pos.x;
		float textPosY = pos.y + currentLabelY - 8f;
		DrawWrappers.DrawText(playerName, textPosX, textPosY, Alignment.Center, outline: true, 0.75f, overrideTextColor ?? Color.White, playerColor, overrideTextColor.HasValue ? Text.Styles.Italic : Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
		deductLabelY(10f);
	}

	public bool drawSubtankHealing()
	{
		if (ownedByLocalPlayer)
		{
			if (usedSubtank != null)
			{
				drawSubtankHealingInner(usedSubtank.health);
				return true;
			}
		}
		else if (netSubtankHealAmount > 0f)
		{
			drawSubtankHealingInner(netSubtankHealAmount);
			netSubtankHealAmount -= Global.spf * 20f;
			if (netSubtankHealAmount <= 0f)
			{
				netSubtankHealAmount = 0f;
			}
			return true;
		}
		return false;
	}

	public void drawSubtankHealingInner(float health)
	{
		Point topLeft = new Point(pos.x - 8f, pos.y - 15f + currentLabelY);
		Point topLeftBar = new Point(pos.x - 2f, topLeft.y + 1f);
		Point botRightBar = new Point(pos.x + 2f, topLeft.y + 15f);
		Global.sprites["menu_subtank"].draw(1, topLeft.x, topLeft.y, 1, 1, null, 1f, 1f, 1f, 1000000L);
		Global.sprites["menu_subtank_bar"].draw(0, topLeftBar.x, topLeftBar.y, 1, 1, null, 1f, 1f, 1f, 1000000L);
		float yPos = 14f * (health / 16f);
		DrawWrappers.DrawRect(topLeftBar.x, topLeftBar.y, botRightBar.x, botRightBar.y - yPos, filled: true, Color.Black, 1f, 1000000L);
		deductLabelY(17f);
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		currentLabelY = 0f - getLabelOffY();
		if (player == Global.level.mainPlayer && player.currentMaverick != this && health > 0f)
		{
			if (commandMode != (int)MaverickModeId.TagTeam) {
				drawHealthBar();
			}
		}
		if (player != Global.level.mainPlayer && player.alliance == Global.level.mainPlayer.alliance)
		{
			drawHealthBar();
			drawName();
		}
		drawSubtankHealing();
		renderDamageText(35f);
		if (showCursor())
		{
			Global.sprites["cursorchar"].draw(0, pos.x + x, pos.y + y + currentLabelY, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			deductLabelY(5f);
		}
	}

	public bool showCursor()
	{
		if (this is StingChameleon sc && sc.isInvisible && ownedByLocalPlayer)
		{
			return true;
		}
		if (player.currentMaverick == this)
		{
			return !player.isTagTeam();
		}
		return false;
	}

	public void changeToIdleOrFall(string transitionSprite = "")
	{
		if (grounded) {
			if (transitionSprite == "" && input.getInputDir(player).x != 0f) {
				changeState(new MRun());
			}
			else if (state is not MIdle) {
				changeState(new MIdle(transitionSprite));
			}
		} else if (state is not MFall) {
			changeState(new MFall(transitionSprite));
		}
	}

	public void changeToIdleRunOrFall() {
		if (grounded) {
			if (input.getInputDir(player).x != 0f) {
				changeState(new MRun());
			}
			if (state is not MIdle) {
				changeState(new MIdle());
			}
		} else if (state is not MFall) {
			changeState(new MFall());
		}
	}

	public void changeToIdleFallOrFly(string transitionSprite = "")
	{
		if (grounded) {
			if (transitionSprite == "" && input.getInputDir(player).x != 0f) {
				changeState(new MRun());
			}
			if (state is not MIdle) {
				changeState(new MIdle(transitionSprite));
			}
			return;
		}
		MaverickState maverickState = state;
		if (maverickState != null && maverickState.wasFlying && ctfFlag == null)
		{
			changeState(new MFly(transitionSprite));
		}
		else if (!(state is MFall))
		{
			changeState(new MFall(transitionSprite));
		}
	}

	public (float x, float y) lastDirPressed = (1, 1);

	public float checkXDir() {
		float dPadDirX = 0;
		bool pressedDir = false;
		if (input.isHeld("left", player)) { dPadDirX--; pressedDir = true; }
		if (input.isHeld("right", player)) { dPadDirX++; pressedDir = true; }
		if (dPadDirX == 0 && pressedDir) {
			dPadDirX = -lastDirPressed.x;
		} else {
			lastDirPressed.x = dPadDirX;
		}
		return dPadDirX;
	}

	public float checkYDir() {
		float dPadDirY = 0;
		bool pressedDir = false;
		if (input.isHeld("up", player)) { dPadDirY--; pressedDir = true; }
		if (input.isHeld("down", player)) { dPadDirY++; pressedDir = true; }
		if (dPadDirY == 0 && pressedDir) {
			dPadDirY = -lastDirPressed.y;
		} else {
			lastDirPressed.y = dPadDirY;
		}
		return dPadDirY;
	}

	public void tagUpdate() {
		if (player.currentMaverick != this && (
			player.currentMaverick != null && player.currentMaverick.state is not MEnter ||
			player.currentMaverick == null && player.character != null && player.character.charState is not WarpIn
		)) {
			if (state is MIdle ||
				state is MJump ||
				state is MFly ||
				state is MFall ||
				state is MLand ||
				state is MRun || 
				state is TSeahorseTeleportState ||
				tagSwitchTime >= tagSwitchTimeLimit
			) {
				changeState(new MExit(pos, true));
			}

			if (state is ArmoredARollState) {
				tagSwitchTimeLimit = 1f;
			} else {
				tagSwitchTimeLimit = Int16.MaxValue;
			}
			if (tagSwitchTimeLimit < Int16.MaxValue - 10) {
				tagSwitchTime += Global.spf;
			} else {
				tagSwitchTime = 0;
			}
		}

		if (player.character != null) {
			health = player.health;
			maxHealth = player.maxHealth;
			shieldHealth = player.shieldHealth;
			usedSubtank = player.character.usedSubtank;
		} else {
			usedSubtank = null;
		}

		if (player.health == 0 && state is not MDie && state is not MExit) {
			changeState(new MDie(false, false));
		}
	}

	public override void releaseGrab(Actor grabber) {
		if (ownedByLocalPlayer) {
			if (state is MGrabbed grabState) {
				grabState.grabTime = 0f;
			}
		} else if (ownedByLocalPlayer && grabber != null) {
			RPC.commandGrabPlayer.sendRpc(
				grabber.netId, netId, CommandGrabScenario.Release, grabber.isDefenderFavored(), 0
			);
		}
	}

	public bool canPickupFlag() {
		if (player.character.dropFlagCooldown > 0f) {
			return false;
		}
		if (commandMode != (int)MaverickModeId.TagTeam) {
			return false;
		}
		if (this is CrystalSnail snail && snail.isShieldGuard) {
			return false;
		}
		if (state is MFly ||
			!canBeDamaged(-1, null, null) ||
			isInvincible(null, null) ||
			sprite.name.Contains("fly") ||
			sprite.name.EndsWith("exit")
		) {
			return false;
		}
		return true;
	}

	public void onFlagPickup(Flag flag) {
		this.ctfFlag = flag;
	}
}
