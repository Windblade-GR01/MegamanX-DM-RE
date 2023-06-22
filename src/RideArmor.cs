using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class RideArmor : Actor, IDamagable 
{
	public float health = 32f;

	public float maxHealth = 32f;

	public static float scrapRideExtraHP = 8;

	public float goliathHealth;

	public float subTankCooldown = 0;

	public const float subTankCooldownMax = 2f;

	public int scannerDamageStacks = 0;

	public float healAmount;

	public float healTime;

	public bool playHealSound;

	public RideArmorState rideArmorState;

	public Character mk5Rider;

	public Character character;

	public Character grabbedCharacter;

	public bool changedStateInFrame;

	public bool isDashing;

	public bool isExploding;

	public float enterCooldown;

	public float goliathTime;

	public float selfDestructTime;

	public const float maxSelfDestructTime = 10f;

	public int raNum;

	public bool isSwimming;

	public bool isWaterHawk;

	public int neutralId;

	public bool claimed;

	public ShaderWrapper colorShader;

	public bool ownedByMK5;

	public int hawkBombCount;

	public int maxHawkBombCount;

	public float consecutiveJumpTimeout;

	public int consecutiveJump;

	private bool colorShadersSet;

	private float dashOffsetTime;

	private int dashOffset;

	private float soundTime;

	private float punchCooldown;

	private float hawkAirGrenadeCooldown;

	private float maxPunchCooldownHawk = 20f/60f;

	private float missileCooldown;

	public float chainSoundTime;

	public float chainTotalSoundTime;

	public Anim hawkElec;

	private bool healedOnEnter;

	private float lastCrashSoundTime;

	public float flyTime;

	public float maxFlyTime = 3f;

	public float hawkSlowTime = 0;

	public Player player => character?.player;

	public bool isNeutral => neutralId != 0;

	public bool isPilotRide = false;

	private bool maxHPSet = false;
	
	public bool manualDisabled = false;

	public RideArmor(Player owner, Point pos, int raNum, int neutralId, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false, bool isPilotRide = false)
		: base(null, pos, netId, ownedByLocalPlayer, dontAddToLevel: true)
	{
		this.isPilotRide = isPilotRide;
		netOwner = owner;
		setRaNum(raNum);
		health = maxHealth;
		this.neutralId = neutralId;
		changeState(new RADeactive(""));
		spriteFrameToSounds["ridearmor_run/2"] = "ridewalk";
		spriteFrameToSounds["ridearmor_run/6"] = "ridewalk2";
		spriteFrameToSounds["goliath_run/2"] = "ridewalkX3";
		spriteFrameToSounds["goliath_run/6"] = "ridewalk2X3";
		spriteFrameToSounds["hawk_run/4"] = "ridewalkX3";
		spriteFrameToSounds["hawk_run/9"] = "ridewalk2X3";
		spriteFrameToSounds["kangaroo_run/4"] = "ridewalkX3";
		spriteFrameToSounds["kangaroo_run/9"] = "ridewalk2X3";
		spriteFrameToSounds["neutralra_run/2"] = "ridewalk";
		spriteFrameToSounds["neutralra_run/6"] = "ridewalk2";
		spriteFrameToSounds["devilbear_run/2"] = "ridewalk";
		spriteFrameToSounds["devilbear_run/7"] = "ridewalk2";
		if (ownedByLocalPlayer)
		{
			setColorShaders();
		}
		useFrameProjs = true;
		splashable = true;
		Global.level.addGameObject(this);
		spriteToCollider["deact*"] = getLowCollider();
		spriteToCollider["warp_beam"] = null;
		netActorCreateId = NetActorCreateId.RideArmor;
		maxHawkBombCount = 3;
		hawkBombCount = maxHawkBombCount;
		if (sendRpc)
		{
			createActorRpc(owner.id);
		}
	}

	public void setColorShaders()
	{
		if (colorShadersSet)
		{
			return;
		}
		colorShadersSet = true;
		if (raNum == 0 && isNeutral)
		{
			if (neutralId % 2 == 1)
			{
				colorShader = Helpers.cloneGenericPaletteShader("paletteChimera");
				colorShader?.SetUniform("palette", 1);
			}
		}
		else if (raNum == 0 && !isPilotRide) {
			colorShader = Helpers.cloneGenericPaletteShader("paletteBlackBear");
			colorShader?.SetUniform("palette", 1);
		}
		else if (raNum == 1 && (isNeutral || isPilotRide))
		{
			colorShader = Helpers.cloneGenericPaletteShader("paletteKangaroo");
			colorShader?.SetUniform("palette", 1);
		}
		else if (raNum == 2 && !isNeutral && !isPilotRide)
		{
			colorShader = Helpers.cloneGenericPaletteShader("paletteHawk");
			colorShader?.SetUniform("palette", 1);
		}
		else if (raNum == 3 && !isNeutral && !isPilotRide)
		{
			colorShader = Helpers.cloneGenericPaletteShader("paletteFrog");
			colorShader?.SetUniform("palette", 1);
		}
	}

	public void setMaxHealth()
	{
		float extraHP = 0;
		if (!isPilotRide || isNeutral) {extraHP = scrapRideExtraHP;}

		if (raNum == 4) {
			maxHealth = 20 + extraHP;;
		} else if (raNum == 2) {
			maxHealth = 16 + extraHP;
			if (netOwner.disguise != null) { maxHealth = 14; }
		}
		else if (raNum == 3) {
			maxHealth = 16 + extraHP;
			if (netOwner.disguise != null) { maxHealth = 14; }
		}
		else {
			maxHealth = 20 + extraHP;
			if (netOwner.disguise != null) { maxHealth = 16; }
		}

		if (!maxHPSet && netOwner != null && netOwner.isPilotVile() && netOwner?.disguise == null) {
			goliathHealth = netOwner.getShieldlMaxHealth();
		}
		if (!maxHPSet && raNum == 4 && !isPilotRide) {
			goliathHealth = MathF.Floor(maxHealth / 2f);
			goliathHealth += netOwner.getShieldlMaxHealth() * 2;
		}

		maxHealth *= netOwner.getHealthModifier();
		if (!maxHPSet) {
			health = maxHealth;
			goliathHealth *= netOwner.getHealthModifier();
		}

		maxHPSet = true;
	}

	public void setRaNum(int raNum)
	{
		this.raNum = raNum;
		setMaxHealth();
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		renderDamageText(35f);
		if (player != null && player.isMainPlayer && flyTime > 0f)
		{
			float healthPct = Helpers.clamp01((6f - flyTime) / 6f);
			float sy = -40f;
			float sx = 0f;
			if (xDir == -1)
			{
				sx = 90f;
			}
			if (raNum == 3)
			{
				sx = 10f;
				if (xDir == -1)
				{
					sx = 80f;
				}
			}
			drawFuelMeter(healthPct, sx, sy);
		}
		if (false && ownedByLocalPlayer && character != null && character.isVileMK5 && !isInvincible(null, null)) {
			float healthBarInnerWidth = 30f;
			Color color = default(Color);
			float healthPct2 = health / maxHealth;
			float width = Helpers.clampMax(MathF.Ceiling(healthBarInnerWidth * healthPct2), healthBarInnerWidth);
			if ((double)healthPct2 > 0.66)
			{
				color = new Color(64, 255, 64);
			}
			else if ((double)healthPct2 <= 0.66 && (double)healthPct2 >= 0.33)
			{
				color = new Color(255, 216, 64);
			}
			else if ((double)healthPct2 < 0.33)
			{
				color = new Color(255, 64, 64);
			}
			float botY = pos.y - 60f;
			DrawWrappers.DrawRect(pos.x - 16f, botY - 5f, pos.x + 16f, botY, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
			DrawWrappers.DrawRect(pos.x - 15f, botY - 4f, pos.x - 15f + width, botY - 1f, filled: true, color, 0f, 999999L);
			if (goliathHealth > 0) {
				var shieldColor = new Color(128, 128, 255);
				float shieldWidth = (goliathHealth / maxHealth) * healthBarInnerWidth;
				DrawWrappers.DrawRect(pos.x - 15f, botY - 4f, pos.x - 15f + shieldWidth, botY - 1f, filled: true, shieldColor, 0f, 999999L);
			}
		}
		if (character == null || !character.isVileMK5 || isMkvPiloting()
			|| (!visible && (rideArmorState is RACalldown || rideArmorState is RADropIn))
		) {
			return;
		}
		Point charPos = character.getCenterPos().addxy(0f, -10f);
		if (character.rideArmor != null) {
			charPos = character.pos.addxy(character.xDir * 5, 10f);
		}
		Point raPos = getCenterPos().addxy(0f, -10f);
		if (currentFrame.POIs.Count > 0) {
			Point poi = currentFrame.POIs[0];
			poi.x *= xDir;
			raPos = (pos.add(poi)).addxy(xDir * 5, 10f);
		}
		Point dirTo = charPos.directionTo(raPos);
		float dist = charPos.distanceTo(raPos);
		float dashLen = 4f;
		dashOffsetTime += Global.spf;
		if (dashOffsetTime > 0f)
		{
			dashOffsetTime = 0f;
			dashOffset++;
			if ((float)dashOffset >= dashLen * 2f)
			{
				dashOffset = 0;
			}
		}
		for (int i = 0; i < MathF.Floor(dist / dashLen); i++)
		{
			Point dash = dirTo.normalize().times(dashLen);
			Point offset = dirTo.normalize().times(dashOffset);
			if (i % 2 == 0)
			{
				DrawWrappers.DrawLine(charPos.x + offset.x, charPos.y + offset.y, charPos.x + dash.x + offset.x, charPos.y + dash.y + offset.y, new Color(byte.MaxValue, 0, 0, 128), 1f, 1000000L);
			}
			charPos.x += dash.x;
			charPos.y += dash.y;
		}
	}

	public override void preUpdate()
	{
		base.preUpdate();
		changedStateInFrame = false;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref subTankCooldown);Helpers.decrementTime(ref subTankCooldown);
		if (raNum == 5)
		{
			if (!ownedByLocalPlayer)
			{
				zIndex = -2000100L;
			}
			else if (!isNeutral)
			{
				if (netOwner.character != null)
				{
					zIndex = netOwner.character.zIndex - 1;
				}
				else
				{
					zIndex = -2000100L;
				}
			}
		}
		// About music.
		// We need to re-code this.
		/*
		if (raNum == 4 && character != null && musicSource == null &&
			!Global.level.isHyperDM() && Global.level.gameMode is not RaidBoss
		) {
			addMusicSource("goliath", getCenterPos(), moveWithActor: true);
		}
		*/
		if (character == null && musicSource != null)
		{
			destroyMusicSource();
		}
		if (!ownedByLocalPlayer || !ownedByMK5 || (!Options.main.mkvRideEnter && raNum != 5))
		{
			return;
		}
		/*
		if (raNum == 5 && character != null && musicSource == null &&
			!Global.level.isHyperDM() && Global.level.gameMode is not RaidBoss
		) {
			addMusicSource("devilbear", getCenterPos(), moveWithActor: true);
		}
		*/
		if (raNum != 5 && (
			rideArmorState is RADeactive
			isExploding ||
			enterCooldown > 0f ||
			isMkvPiloting()
		)) {
			return;
		}
		Point mk5Pos = getMK5Pos();
		if (raNum != 5) {
			mk5Pos = mk5Pos.addxy(0, 20);
		}
		foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, -2f, null))
		{
			if (trigger.gameObject is Character chr &&
				chr.isVileMK5 &&
				chr.player == netOwner &&
				(raNum == 5 || MathF.Abs(mk5Pos.x - chr.pos.x) <= 18) &&
				chr.pos.y <= mk5Pos.y + 10f &&
				chr.canLandOnRideArmor()
			) {
				if (raNum == 5) {
					mk5Rider = chr;
					chr.mk5RideArmorPlatform = this;
					if (rideArmorState is RADeactive) {
						changeState(new RAIdle("ridearmor_activating"), forceChange: true);
					}
					break;
				} else {
					putCharInRideArmor(chr);
					break;
				}
			}
		}
		if (mk5Rider != null) {
			mk5Rider.changePos(mk5Pos.addxy(0, 1));
			if (mk5Rider?.mk5RideArmorPlatform == null) {
				mk5Rider = null;
			}
		}
	}

	public Point getMK5Pos()
	{
		return getFirstPOIOrDefault().addxy(0f, 0f);
	}

	public bool isVileNArmor()
	{
		if (raNum == 0)
		{
			return !isNeutral;
		}
		return false;
	}

	public override void postUpdate()
	{
		Player player = this.player ?? netOwner;
		base.postUpdate();
		updateProjectileCooldown();
		if (grounded && flyTime > 0f)
		{
			flyTime -= Global.spf * 2f;
			if (flyTime < 0f)
			{
				flyTime = 0f;
			}
		}
		if (!isUnderwater())
		{
			isSwimming = false;
		}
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
			if (selfDestructTime >= 10f && health > 0)
			{
				if (ownedByLocalPlayer && !isNeutral) {
					rideDeathAward(null);
				}
				explode();
				return;
			}
		}
		isWaterHawk = false;
		if (raNum == 2 && isUnderwater()) {
			isWaterHawk = true;
		}
		if (isWaterHawk && hawkElec == null) {
			hawkElec = new Anim(pos.addxy(0f, -20f), "hawk_elec", 1, null, destroyOnEnd: false);
		}
		if (hawkElec != null) {
			hawkElec.changePos(pos.addxy(0f, -30f));
			if (selfDestructTime == 0f && !isWaterHawk) {
				hawkElec.destroySelf();
				hawkElec = null;
			}
		}
		if (!ownedByLocalPlayer) {
			return;
		}
		/*
		// This causes bugs and is not needed. Why this exists GM19?
		if (!ownedByLocalPlayer)
		{
			if (!sprite.name.Contains("_run"))
			{
				return;
			}
			soundTime += Global.spf;
			if (soundTime > 0.45f)
			{
				soundTime = 0f;
				if (Helpers.randomRange(0, 1) == 0)
				{
					playSound("rideArmorWalk");
				}
				else
				{
					playSound("rideArmorWalk2");
				}
			}
			return;
		}
		*/
		if (pos.y > Global.level.killY)
		{
			incPos(new Point(0f, 50f));
			applyDamage(null, null, 2000f, null);
		}
		if (grabbedCharacter != null && !string.IsNullOrEmpty(rideArmorState.carrySprite) && !isAttacking())
		{
			changeSprite(rideArmorState.carrySprite, resetFrame: true);
		}
		else if (rideArmorState.inTransition() && isAnimOver() && !Global.level.gameMode.isOver)
		{
			rideArmorState.sprite = rideArmorState.defaultSprite;
			changeSprite(rideArmorState.sprite, resetFrame: true);
		}
		if (grabbedCharacter != null && (!Global.level.gameObjects.Contains(grabbedCharacter) || !(grabbedCharacter.charState is VileMK2Grabbed)))
		{
			grabbedCharacter = null;
			rideArmorState.sprite = rideArmorState.defaultSprite;
			changeSprite(rideArmorState.sprite, resetFrame: true);
		}
		if (punchCooldown > 0f)
		{
			punchCooldown -= Global.spf;
			Character obj = character;
			if (obj != null && obj.isHyperX)
			{
				punchCooldown -= Global.spf;
			}
			if (punchCooldown < 0f)
			{
				punchCooldown = 0f;
			}
		}
		if (hawkAirGrenadeCooldown > 0) {
			hawkAirGrenadeCooldown -= Global.spf;
			if (hawkAirGrenadeCooldown < 0) hawkAirGrenadeCooldown = 0;
		}
		if (enterCooldown >= 0f)
		{
			enterCooldown -= Global.spf;
			if (enterCooldown < 0f)
			{
				enterCooldown = 0f;
			}
		}
		if (isExploding)
		{
			return;
		}
		if (ownedByMK5 && (netOwner.character == null || netOwner.character.charState is Die)
			&& rideArmorState is not RACalldown && rideArmorState is not RADropIn
		) {
			changeState(new RADeactive(), forceChange: true);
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
					if (player == Global.level.mainPlayer || playHealSound)
					{
						playSound("heal", forcePlay: true, sendRpc: true);
					}
				}
			}
		}
		Helpers.decrementTime(ref missileCooldown);
		Character obj2 = character;
		if (obj2 != null && obj2.isHyperX)
		{
			Helpers.decrementTime(ref missileCooldown);
		}
		if (consecutiveJumpTimeout > 0f)
		{
			consecutiveJumpTimeout -= Global.spf;
			if (consecutiveJumpTimeout <= 0f)
			{
				consecutiveJumpTimeout = 0f;
				consecutiveJump = 0;
			}
		}
		if (sprite.name.Contains("attack") && (raNum == 2 || raNum == 3) &&
			sprite.frameIndex == 1 && missileCooldown == 0f
		) {
			bool isBombDrop = sprite.name.EndsWith("down2");
			if (raNum == 2)
			{
				missileCooldown = maxPunchCooldownHawk;
				for (int j = 0; j < base.currentFrame.POIs.Count; j++)
				{
					Point poi2 = base.currentFrame.POIs[j];
					if (!(base.currentFrame.POITags[j] == "b"))
					{
						continue;
					}
					Point shootPos2 = pos.addxy(poi2.x * (float)xDir, poi2.y);
					if (!isBombDrop)
					{
						new MechMissileProj(new MechMissileWeapon(player), shootPos2, xDir, sprite.name.Contains("down"), player, player.getNextActorNetId(), rpc: true);
						new Anim(shootPos2, "dust", 1, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).vel = new Point(0f, -100f);
						continue;
					}
				}
				if (!isBombDrop)
				{
					playSound("hawkShootX3", forcePlay: false, sendRpc: true);
				}
				else if (character.charState is InRideArmor charaSt){
					charaSt.tossGrenade();
				}
			}
			else if (raNum == 3 && !(rideArmorState is RAGroundPound) && !(rideArmorState is RAGroundPoundStart))
			{
				missileCooldown = 1f;
				for (int i = 0; i < base.currentFrame.POIs.Count; i++)
				{
					Point poi = base.currentFrame.POIs[i];
					if (base.currentFrame.POITags[i] == "b")
					{
						Point shootPos = pos.addxy(poi.x * (float)xDir, poi.y);
						new TorpedoProj(new MechTorpedoWeapon(player), shootPos, xDir, player, 2, player.getNextActorNetId(), null, rpc: true);
					}
				}
				playSound("frogShootX3", forcePlay: false, sendRpc: true);
			}
		}
		bool attackConditionMet = canAttack() && character.player.input.isPressed("shoot", character.player) && punchCooldown == 0f;
		if (raNum == 5)
		{
			attackConditionMet = canAttack() && character.player.input.isHeld("shoot", character.player);
		}
		if (attackConditionMet)
		{
			if (rideArmorState is RARun) {
				changeState(new RAIdle(), forceChange: true);
			}
			if (rideArmorState is RAJump) {
				changeState(new RAFall(), forceChange: true);
			}
			if (raNum == 1) {
				punchCooldown = 0.8f;
			}
			else if (raNum == 2) {
				punchCooldown = maxPunchCooldownHawk;
			} else {
				punchCooldown = 0.56f;
			}
			string attackSprite = rideArmorState.attackSprite;
			/*if (raNum == 2 && character.player.input.isHeld("down", character.player)
				&& !grounded && !rideArmorState.inTransition()
			) {
				attackSprite = "hawk_attack_air_down";
			}*/
			changeSprite(attackSprite, resetFrame: true);
			if (isHiding()) {
				punchCooldown *= 2;
			}
		}
		/*
		else if (canAttack() && player.isVile && player.input.isPressed("special1", player) && punchCooldown == 0f && player.input.isHeld("down", player) && raNum == 2 && player.vileNapalmWeapon.shootTime == 0f && !rideArmorState.inTransition() && hawkBombCount > 0)
		{
			hawkBombCount--;
			Napalm targetCooldownWeapon = player.vileNapalmWeapon;
			if (targetCooldownWeapon.type == 3 || targetCooldownWeapon.type == -1)
			{
				targetCooldownWeapon = new Napalm(NapalmType.RumblingBang);
			}
			character.setVileShootTime(player.vileNapalmWeapon, 2f, targetCooldownWeapon);
			punchCooldown = 0.56f;
			changeSprite("hawk_attack_air_down2", resetFrame: false);
		}
		*/
		if (isAttacking() && isAnimOver())
		{
			changeSprite(rideArmorState.defaultSprite, resetFrame: true);
		}
		if (character != null &&
			(!character.isVileMK5 && !checkMK1Platform(character)
				|| character.ownedByLocalPlayer && character.vileStartRideArmor != this) &&
			(character.destroyed || character.charState is not InRideArmor) &&
			rideArmorState is not RACalldown && rideArmorState is not RADropIn
		) {
			enterCooldown = 0.5f;
			character.rideArmor = null;
			removeCharacter();
			changeState(new RADeactive(), forceChange: true);
		}
		else if (character != null &&
			character.isVileMK5 &&
			character.vileStartRideArmor == this &&
			(character.destroyed || !character.canLinkMK5())
		) {
			enterCooldown = 0.5f;
			unlinkMK5();
		}
		else
		{
			rideArmorState.update();
		}
		if (character != null && (!character.isVileMK5 && !checkMK1Platform(character) || isMkvPiloting()))
		{
			Point charPos = character.getCharRideArmorPos();
			character.xDir = xDir;
			character.changePos(pos.add(charPos));
		}
	}

	public void addCharacter(Character character)
	{
		this.character = character;
	}

	public void removeCharacter()
	{
		character = null;
		claimed = false;
	}

	public void addHealth(float amount)
	{
		healAmount += amount;
	}

	private bool canGrab()
	{
		return false;
	}

	public bool canAttack()
	{
		if (character == null)
		{
			return false;
		}
		bool ignoreRideArmorHide = false;
		if (raNum == 3)
		{
			ignoreRideArmorHide = false;
		}
		if (character.sprite != null
			&& (character.sprite.name.Contains("ra_hide") || character.sprite.name.Contains("ra_show"))
			&& character.sprite.frameIndex < 3
		) {
			return false;
		}
		if (missileCooldown > 0f)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(rideArmorState.attackSprite) && !character.isInvulnerable(ignoreRideArmorHide, factorHyperMode: true))
		{
			return !sprite.name.Contains("attack");
		}
		return false;
	}

	public bool isSpawning()
	{
		if (character != null && character.isSpawning())
		{
			return true;
		}
		if (rideArmorState is RADropIn)
		{
			return true;
		}
		return false;
	}

	public void changeState(RideArmorState newState, bool forceChange = false, bool resetFrame = true)
	{
		if ((rideArmorState == null || newState == null || !(rideArmorState.GetType() == newState.GetType())) && (!changedStateInFrame || forceChange))
		{
			changedStateInFrame = true;
			newState.rideArmor = this;
			changeSprite(newState.sprite, resetFrame: resetFrame);
			RideArmorState oldState = rideArmorState;
			oldState?.onExit(newState);
			rideArmorState = newState;
			newState.onEnter(oldState);
		}
	}

	public bool canBeEntered()
	{
		if (rideArmorState is RADeactive && !rideArmorState.inTransition() && character == null ||
			character != null && character.isVileMK5 && rideArmorState is RADeactive
		) {
			return raNum != 5;
		}
		return false;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is MoveZone moveZone) {
			xPushVel = moveZone.moveVel.x;
			yPushVel = moveZone.moveVel.y;
		}

		if (isExploding || enterCooldown > 0f || !canBeEntered() || !(other.otherCollider.actor is Character chr) || !chr.canEnterRideArmor() || !(chr.charState is Fall fallState) || !(MathF.Abs(chr.pos.x - pos.x) < 10f))
		{
			return;
		}
		if (Global.serverClient != null)
		{
			if (isNeutral)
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
			else if (chr?.vileStartRideArmor != this)
			{
				return;
			}
		} else if (!isNeutral && netOwner != chr?.player) {
			return;
		}
		else if (!isNeutral && chr.player != netOwner)
		{
			return;
		}
		if (checkMK1Platform(chr)) {
			mk5Rider = chr;
			addCharacter(chr);
			chr.rideArmor = this;
			chr.mk5RideArmorPlatform = this;
			if (rideArmorState is RADeactive) {
				changeState(new RAIdle("ridearmor_activating"), forceChange: true);
			}
			return;
		}
		putCharInRideArmor(chr);
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (hitbox == null || player == null || sprite?.name == null)
		{
			return null;
		}
		Projectile proj = null;
		if (player == null) {
			return proj;
		}

		if (sprite.name.Contains("attack"))
		{
			if (raNum == 0)
			{
				proj = new GenericMeleeProj(
					new MechPunchWeapon(player), centerPoint,
					ProjIds.MechPunch, player, owningActor: this
				);
			}
			else if (raNum == 1)
			{
				proj = new GenericMeleeProj(
					new MechKangarooPunchWeapon(player), centerPoint,
					ProjIds.MechKangarooPunch, player, owningActor: this
				);
			}
			else if (raNum == 4)
			{
				proj = new GenericMeleeProj(
					new MechGoliathPunchWeapon(player), centerPoint,
					ProjIds.MechGoliathPunch, player, owningActor: this
				);
			}
			else if (raNum == 5)
			{
				proj = new GenericMeleeProj(
					new MechDevilBearPunchWeapon(player), centerPoint,
					ProjIds.MechDevilBearPunch, player, owningActor: this
				);
			}
		}
		else if (sprite.name.Contains("charge"))
		{
			proj = new GenericMeleeProj(
				new MechChainChargeWeapon(player), centerPoint,
				ProjIds.MechChain, player, owningActor: this
			);
		}
		else if (hitbox.name == "stomp" && deltaPos.y > 150f * Global.spf && character != null && !character.isInvulnBS.getValue())
		{
			bool canDamage = deltaPos.y > 150f * Global.spf;
			float? overrideDamage = (sprite.name.EndsWith("groundpound") ? new float?(4f) : null);
			if (!canDamage)
			{
				overrideDamage = 0f;
			}
			ProjIds overrideProjId = (sprite.name.EndsWith("groundpound") ? ProjIds.MechFrogGroundPound : ProjIds.MechStomp);
			/*
			if (raNum == 0)
			{
				proj = new GenericMeleeProj(new MechStompWeapon(player), centerPoint, ProjIds.MechStomp, player, (!canDamage) ? new float?(0f) : null);
			}
			if (raNum == 1)
			{
				proj = new GenericMeleeProj(new MechKangarooStompWeapon(player), centerPoint, ProjIds.MechStomp, player, (!canDamage) ? new float?(0f) : null);
			}
			if (raNum == 2)
			{
				proj = new GenericMeleeProj(new MechHawkStompWeapon(player), centerPoint, ProjIds.MechStomp, player, (!canDamage) ? new float?(0f) : null);
			}
			*/
			if (raNum == 3)
			{
				proj = new GenericMeleeProj(
					new MechFrogStompWeapon(player), centerPoint,
					overrideProjId, player, overrideDamage,
					owningActor: this
				);
			}
			/*
			if (raNum == 4)
			{
				proj = new GenericMeleeProj(new MechGoliathStompWeapon(player), centerPoint, ProjIds.MechStomp, player, (!canDamage) ? new float?(0f) : null);
			}
			if (raNum == 5)
			{
				proj = new GenericMeleeProj(new MechDevilBearStompWeapon(player), centerPoint, ProjIds.MechStomp, player, (!canDamage) ? new float?(0f) : null);
			}
			*/
		}
		return proj;
	}

	public void putCharInRideArmor(Character chr)
	{
		addCharacter(chr);
		chr.rideArmor = this;
		chr.changeState(new InRideArmor(), forceChange: true);
		if (!chr.isVileMK5 || isNeutral || rideArmorState is RADeactive) {
			changeState(new RAIdle("ridearmor_activating"), forceChange: true);
		}
		if (!healedOnEnter && raNum == 4 && character.ownedByLocalPlayer && character.vileStartRideArmor == this)
		{
			healedOnEnter = true;
			character.fillHealthToMax();
		}
	}

	public void linkMK5(Character character)
	{
		addCharacter(character);
		if (rideArmorState is RADeactive) {
			changeState(new RAIdle("ridearmor_activating"), forceChange: true);
		}
	}

	public void unlinkMK5()
	{
		removeCharacter();
		if (rideArmorState is not RACalldown && rideArmorState is not RADropIn)
		{
			changeState(new RADeactive(), forceChange: true);
		}
	}

	public void addDamageText(string text)
	{
		int xOff = 0;
		int yOff = 0;
		for (int i = damageTexts.Count - 1; i >= 0; i--)
		{
			if (damageTexts[i].time < 0.1f)
			{
				yOff -= 8;
			}
		}
		damageTexts.Add(new DamageText(text, 0f, pos, new Point(xOff, yOff), isHeal: false));
	}

	public void playHurtAnim()
	{
		if (ownedByLocalPlayer)
		{
			new Anim(pos.addxy(0f, -25f), "ra_elec", 1, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer: true, this);
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (damage > 0f && owner != null)
		{
			addDamageTextHelper(owner, damage, maxHealth, sendRpc: true);
		}

		// Damage happens here.
		if (goliathHealth > 0) {
			goliathHealth -= damage;
			if (goliathHealth < 0) {
				// Only Goliath has the IK shield damage mitiagtion.
				if (raNum != 4) { health += goliathHealth; }
				goliathHealth = 0;
			}
		} else {
			health -= damage;
		}

		if (!isNeutral && owner != null && owner != netOwner && weaponIndex.HasValue && damage > 0) {
			damageHistory.Add(new DamageEvent(owner, weaponIndex.Value, projId, envKillOnly: false, Global.time));
		}

		if (health <= 0f)
		{
			health = 0f;
		}
		if (health <= 0f)
		{
			if (character != null &&
				(!character.isVileMK5 || isMkvPiloting()) &&
				character.vileStartRideArmor == this
			) {
				character.invulnTime = 1f;
			}

			if (ownedByLocalPlayer && !isNeutral) {
				// Award scrap to the killer.
				rideDeathAward(weaponIndex);
			}

			explode();
		}
	}

	public void rideDeathAward(int? weaponIndex) {
		if (isNeutral) {
			return;
		}
		int? assisterProjId = null;
		int? assisterWeaponId = null;
		Player killer = null;
		Player assister = null;
		getKillerAndAssister(
			netOwner, ref killer, ref assister, ref weaponIndex,
			ref assisterProjId, ref assisterWeaponId
		);
		byte scrapReward = 1;
		/*
		if (character != null && character.isLastStand) {
			scrapReward = 2;
		}
		*/
		creditRideKill(scrapReward, netOwner, killer, assister, weaponIndex);
		RPC.creditKillOther.sendRpc(0, 0, scrapReward, netOwner, killer, assister, weaponIndex);
	}

	// ------------------------------------------------
	// Death state
	public static void creditRideKill(
		int scrapReward, Player victim, Player killer,
		Player assister, int? weaponIndex
	) {
		if (killer != null && killer != victim) {
			killer.rideKills += 1;
			if (killer.rideKills >= 4) {
				killer.addKill();
				killer.rideKills = 0;
				if (Global.isHost && (
					Global.level.gameMode is TeamDeathMatch ||
					Global.level.isTripleTeamMode()
				)) {
					if (killer.alliance == 0) {
						Global.level.gameMode.bluePoints++;
					} else if (killer.alliance == 1) {
						Global.level.gameMode.redPoints++;
					} else if (killer.alliance == 2) {
						Global.level.gameMode.team3Points++;
					} else if (killer.alliance == 3) {
						Global.level.gameMode.team4Points++;
					}
					Global.level.gameMode.syncTeamScores();
				}
			}
			killer.awardScrap();
		}
		if (assister != null && assister != victim) {
			assister.rideKills += 1;
			if (assister.rideKills >= 3) {
				assister.addAssist();
				assister.rideKills = 0;
			}
			assister.awardScrap();
		}
		Global.level.gameMode.addKillFeedEntry(
			new KillFeedEntry(killer, assister, victim, weaponIndex, specialVictim: 1)
		);
	}

	public void explode(bool shrapnel = false)
	{
		if (ownedByLocalPlayer && !isExploding)
		{
			health = 0;
			isExploding = true;
			sprite.frameSpeed = 0f;
			Point centerPos = pos.addxy(0f, -30f);
			explodeAnim(centerPos, shrapnel);
			rideArmorState.onExit(null);
			destroySelf();
		}
	}

	public void explodeAnim(Point centerPos, bool shrapnel = false)
	{
		if (!ownedByLocalPlayer)
		{
			return;
		}
		string raName = getRaTypeName();
		Global.level.addEffect(new ExplodeDieEffect(netOwner, centerPos, pos, raName + "_idle", 1, zIndex, isExploderVisible: false, 15, 0.5f, isMaverick: false));
		string piecesSpriteName = raName + "_pieces";
		if (raNum == 4)
		{
			piecesSpriteName = "goliath_pieces";
		}
		int frameCount = Global.sprites[piecesSpriteName].frames.Count;
		List<Point> shrapnelVels = getShrapnelVels(frameCount);
		bool hasRaColorShader = colorShader != null;
		for (int i = 0; i < frameCount; i++)
		{
			Actor piece;
			if (!shrapnel)
			{
				Point point = centerPos.addxy(Helpers.randomRange(-20, 20), Helpers.randomRange(-20, 20));
				string spriteName = piecesSpriteName;
				ushort? num = netOwner.getNextActorNetId();
				bool hasRaColorShader2 = hasRaColorShader;
				piece = new Anim(point, spriteName, 1, num, destroyOnEnd: false, sendRpc: true, ownedByLocalPlayer: true, null, null, null, fadeIn: false, hasRaColorShader2);
				piece.useGravity = true;
				piece.vel = new Point(Helpers.randomRange(-300, 300), Helpers.randomRange(-300, 25));
			}
			else
			{
				piece = new RAShrapnelProj(new VileLaser(VileLaserType.NecroBurst), centerPos, piecesSpriteName, 1, hasRaColorShader, netOwner, netOwner.getNextActorNetId(), rpc: true);
				piece.vel = shrapnelVels[i];
			}
			piece.frameIndex = i;
			piece.frameSpeed = 0f;
		}
	}

	public List<Point> getShrapnelVels(int frameCount)
	{
		List<Point> shrapnelVels = new List<Point>();
		float angle = 0f;
		for (int i = 0; i < frameCount; i++)
		{
			shrapnelVels.Add(Point.createFromAngle(angle).times(450f));
			angle -= (float)(360 / frameCount);
		}
		return shrapnelVels;
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		if (Global.level.isRace())
		{
			return false;
		}
		if (character == null)
		{
			return false;
		}
		if (!character.isInvulnerable(ignoreRideArmorHide: true))
		{
			return character.player.alliance != damagerAlliance;
		}
		return false;
	}

	public bool isInvincible(Player attacker, int? projId)
	{
		if (raNum == 5)
		{
			return true;
		}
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
			if (health < maxHealth)
			{
				playHealSound = true;
			}
			commonHealLogic(healer, healAmount, health, maxHealth, drawHealText);
			this.healAmount = healAmount;
		}
	}

	public override Collider getTerrainCollider() {
		if (physicsCollider == null) {
			return null;
		}
		return new Collider(
			new Rect(0f, 0f, 26, 46).getPoints(),
			false, this, false, false,
			HitboxFlag.Hurtbox, new Point(0, 0)
		);
	}

	public override Collider getGlobalCollider()
	{
		int yHeight = 50;
		if (raNum == 5)
		{
			yHeight = 60;
		}
		return new Collider(new Rect(0f, 0f, 26f, yHeight).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getLowCollider()
	{
		return new Collider(new Rect(0f, 0f, 26f, 40f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public bool isAttacking()
	{
		if (!sprite.name.Contains("attack") && !sprite.name.Contains("grab") && !sprite.name.Contains("grab_punch") && !sprite.name.Contains("chain"))
		{
			return sprite.name.Contains("charge");
		}
		return true;
	}

	public float getDashSpeed()
	{
		if (isDashing && (raNum != 3 || (!isUnderwater() && !isWading())))
		{
			if (xFlinchPushVel != 0) {
				return 1.25f;
			}
			if (raNum != 3)
			{
				return 2.5f;
			}
			return 1.5f;
		}
		return 1f;
	}

	public float getRunSpeed() {
		if (xFlinchPushVel != 0) {
			return 15f;
		}
		float runSpeed = 60f;

		if (raNum == 3) {
			if (isSwimming) {
				runSpeed = 150f;
			} else {
				runSpeed = 120f;
			}
		}
		else if (raNum == 2) {
			if (isWaterHawk) {
				runSpeed = 50f;
			} else {
				runSpeed = 66f;
			}
		}
		else if (raNum == 1 || raNum == 4) {
			runSpeed = 54f; 
		}
		if (raNum != 2 && raNum != 3 && rideArmorState is RAFall jumpState && jumpState.hovering) {
			if (raNum == 2) {
				runSpeed *= 0.25f;
			}
			runSpeed *= 0.5f;
		}
		if (isHiding()) {
			runSpeed *= 0.75f;
		}
		return runSpeed;
	}

	public float getJumpPower()
	{
		/*
		if (isNeutral)
		{
			if (raNum == 0)
			{
				return 316.25f;
			}
			if (raNum == 1)
			{
				return 295.625f;
			}
		}
		*/
		if (isHiding()) {
			return 275f * 0.8f;
		}
		return 275f;
	}

	public bool canDash()
	{
		if (isMkvPiloting() && !isNeutral) {
			return false;
		}
		if (!isAttacking() && character.flag == null && !isHiding() && raNum != 3)
		{
			return true;
		}
		return false;
	}

	public bool canDoFailedDash()
	{
		if (!isAttacking() && (raNum != 3 || raNum == 3 && isHiding())) {
			return true;
		}
		return false;
	}

	public bool isHiding() {
		if (character == null || !character.player.isVile || character.isVileMK5 && !isMkvPiloting()) {
			return false;
		}
		return (character.charState as InRideArmor)?.isHiding == true;
	}

	public Point? getCarryPos()
	{
		Frame cf = sprite.getCurrentFrame();
		if (cf == null || cf.POIs.Count < 2)
		{
			return null;
		}
		Point offset = cf.POIs[1];
		offset.x *= xDir;
		return pos.add(offset);
	}

	public override void changeSprite(string spriteName, bool resetFrame)
	{
		spriteName = spriteName?.Replace("ridearmor_", getRaTypeName() + "_");
		string oldSpriteName = sprite?.name ?? "";
		base.changeSprite(spriteName, resetFrame: resetFrame);
		if (!(oldSpriteName == spriteName) && !ownedByLocalPlayer)
		{
			spriteName = spriteName ?? "";
			if (spriteName.Contains("dash") && !oldSpriteName.Contains("dash"))
			{
				new Anim(pos, "dash_sparks", xDir, null, destroyOnEnd: true);
				playSound("ridedash");
			}
			if (spriteName.Contains("jump") && !oldSpriteName.Contains("jump"))
			{
				playSound("ridejump");
			}
			if (spriteName.Contains("land") && !oldSpriteName.Contains("land"))
			{
				playCrashSound();
			}
		}
	}

	public void playCrashSound()
	{
		if (Global.time - lastCrashSoundTime > 0.33f)
		{
			if (raNum == 3)
			{
				playSound("frogLand");
			}
			else
			{
				playSound("crash");
			}
		}
		lastCrashSoundTime = Global.time;
	}

	public string getRaTypeName()
	{
		if (raNum == 1)
		{
			return "kangaroo";
		}
		if (raNum == 2)
		{
			return "hawk";
		}
		if (raNum == 3)
		{
			return "frog";
		}
		if (raNum == 4)
		{
			return "goliath";
		}
		if (raNum == 5)
		{
			return "devilbear";
		}
		if (!isNeutral)
		{
			return "ridearmor";
		}
		return "neutralra";
	}

	public string getRaTypeFriendlyName()
	{
		if (raNum == 1)
		{
			return "Kangaroo Armor";
		}
		if (raNum == 2)
		{
			return "Hawk Armor";
		}
		if (raNum == 3)
		{
			return "Frog Armor";
		}
		if (raNum == 4)
		{
			return "Goliath Armor";
		}
		if (raNum == 5)
		{
			return "Devil's Bear";
		}
		return "Black Bear";
	}

	public override void destroySelf(string spriteName = null, string fadeSound = null, bool disableRpc = false, bool doRpcEvenIfNotOwned = false, bool favorDefenderProjDestroy = false, Point? spriteOffset = null)
	{
		if (rideArmorState is RAFall)
		{
			(rideArmorState as RAFall).hoverExhaust?.destroySelf();
		}
		if (hawkElec != null)
		{
			hawkElec.destroySelf();
		}
		if (character != null && !(character.charState is Die))
		{
			if (character.player.weapon is MechMenuWeapon)
			{
				player.changeWeaponSlot(0);
			}
			if (character.alreadySummonedNewMech)
			{
				player.weapons.RemoveAll((Weapon w) => w is MechMenuWeapon);
			}
			if (!character.isVileMK5 || isMkvPiloting()) {
				character.changeState(new Fall(), forceChange: true);
				if (!checkMK1Platform(character)) {
					character.changePos(pos.addxy(0f, -10f));
				}
			}
			removeCharacter();
		}
		base.destroySelf(spriteName, fadeSound, disableRpc, doRpcEvenIfNotOwned);
	}

	public override List<ShaderWrapper> getShaders()
	{
		List<ShaderWrapper> shaders = base.getShaders() ?? new List<ShaderWrapper>();
		if (colorShader != null)
		{
			shaders.Add(colorShader);
		}
		return shaders;
	}
	/*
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
	*/

	public bool isMkvPiloting(bool checkOwnership = false) {
		if (character != null &&
			character.isVileMK5 &&
			character.rideArmor == this && 
			(!checkOwnership || character.vileStartRideArmor == this) &&
			character.charState is InRideArmor
		) {
			return true;
		}
		return false;
	}

	public bool checkMK1Platform(Character character) {
		if (!isNeutral && isPilotRide && character != null &&
			character.isVileMK1 && character.player.isPilotVile()
		) {
			return true;
		}
		return false;
	}
}
