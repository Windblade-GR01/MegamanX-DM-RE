using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class Actor : GameObject
{
	public Sprite sprite;

	public bool useFrameProjs;

	public Dictionary<string, List<Projectile>> spriteFrameToProjs = new Dictionary<string, List<Projectile>>();

	public List<Projectile> globalProjs = new List<Projectile>();

	public Dictionary<string, string> spriteFrameToSounds = new Dictionary<string, string>();

	public int xDir;

	public int yDir;

	public int xtremeSpeedBuffNum = 0;

	public static readonly float xtremeSpeedBuffSpeed = 0.345f;

	public Point pos;

	public Point prevPos;

	public Point deltaPos;

	public Point lastGroundedPos;

	public Point vel;

	public float xPushVel;

	public float yPushVel;

	public float xFlinchPushVel;
	
	public float xDamagerPushVel;

	public float xIceVel;

	public float xSwingVel;

	public float landingVelY;

	public bool immuneToKnockback;

	public bool isPlatform;
	
	public bool isNonClimbablePlatform;

	public bool platformAllianceOnly;

	public Dictionary<int, SoundWrapper> netSounds = new Dictionary<int, SoundWrapper>();

	public string startSound;

	public bool isStatic;

	public bool startMethodCalled;

	public float? _angle;

	public bool customAngleRendering;

	public bool useGravity;

	public float gravityWellTime;

	public bool canBeGrounded = true;

	public bool grounded;

	public bool groundedIce;

	public bool ignoreIce;

	public Dictionary<RenderEffectType, RenderEffect> renderEffects = new Dictionary<RenderEffectType, RenderEffect>();

	public long zIndex;

	public bool visible = true;

	public bool timeSlow;

	public bool destroyed;

	public ShaderWrapper genericShader;

	public float alpha = 1f;

	public float xScale = 1f;

	public float yScale = 1f;

	public float gravityModifier = 1f;

	public bool reversedGravity;

	public float reversedGravityOffset = 40;

	public float gravityWellModifier = 1f;

	public MusicWrapper musicSource;

	public bool checkLadderDown;

	public List<DamageText> damageTexts = new List<DamageText>();

	//public ShaderWrapper invisibleShader;

	public AfterImageRenderer afterImageRenderer;

	//public AfterImageRenderer afterImageRendererSpeedDevil;

	public List<DamageEvent> damageHistory = new List<DamageEvent>();

	public NetcodeModel? netcodeOverride;

	public bool ownedByLocalPlayer;

	public ushort? netId;

	public float? netXPos;

	public float? netYPos;

	public Point netIncPos;

	public int? netSpriteIndex;

	public int? netFrameIndex;

	public int? netXDir;

	public int? netYDir;

	public float? netAngle;

	public bool stopSyncingNetPos;

	public bool syncScale;

	private Point lastPos;

	private int lastSpriteIndex;

	private int lastFrameIndex;

	private int lastXDir;

	private int lastYDir;

	private float? lastAngle;

	public float lastNetUpdate;

	public NetActorCreateId netActorCreateId;

	public Player netOwner;

	private float createRpcTime;

	public bool splashable;

	private Anim _waterWade;

	public float lastWaterY;

	public float underwaterTime;

	public float bubbleTime;

	public float bigBubbleTime;

	public float waterTime;

	public bool destroyPosSet;

	public float destroyPosTime;

	public float maxDestroyTime;

	public const int labelCursorOffY = 5;

	public const int labelWeaponIconOffY = 18;

	public const int labelKillFeedIconOffY = 9;

	public const int labelAxlAimModeIconOffY = 15;

	public const int labelCooldownOffY = 15;

	public const int labelSubtankOffY = 17;

	public const int labelStatusOffY = 20;

	public const int labelHealthOffY = 6;

	public const int labelNameOffY = 10;

	public float currentLabelY;

	private Collider _globalCollider;

	public HashSet<Tuple<Collider, Collider>> collidedInFrame = new HashSet<Tuple<Collider, Collider>>();

	public Dictionary<string, Collider> spriteToCollider = new Dictionary<string, Collider>();

	public Flag ctfFlag;

	public int frameIndex
	{
		get
		{
			return sprite.frameIndex;
		}
		set
		{
			if (sprite != null)
			{
				sprite.frameIndex = value;
			}
		}
	}

	public float frameSpeed
	{
		get
		{
			return sprite.frameSpeed;
		}
		set
		{
			if (sprite != null)
			{
				sprite.frameSpeed = value;
			}
		}
	}

	public float frameTime
	{
		get
		{
			return sprite.frameTime;
		}
		set
		{
			if (sprite != null)
			{
				sprite.frameTime = value;
			}
		}
	}

	public float animTime
	{
		get
		{
			return sprite.animTime;
		}
		set
		{
			if (sprite != null)
			{
				sprite.animTime = value;
			}
		}
	}

	public int loopCount => sprite.loopCount;

	public bool gravityWellable
	{
		get
		{
			if (!(this is Character) && !(this is RideArmor) && !(this is Maverick))
			{
				return this is RideChaser;
			}
			return true;
		}
	}

	public string name { get; set; }

	public Dictionary<string, float> projectileCooldown { get; set; } = new Dictionary<string, float>();


	public Dictionary<int, float> flinchCooldown { get; set; } = new Dictionary<int, float>();

	public Dictionary<string, float> grabHitCooldown = new();


	public Anim waterWade
	{
		get
		{
			if (_waterWade == null)
			{
				_waterWade = new Anim(pos, "wade", 1, null, destroyOnEnd: false);
			}
			return _waterWade;
		}
	}

	public float? angle
	{
		get
		{
			return _angle;
		}
		set
		{
			_angle = value;
			if (value.HasValue)
			{
				if (_angle < 0f)
				{
					_angle += 360f;
				}
				if (_angle > 360f)
				{
					_angle -= 360f;
				}
			}
		}
	}

	public Frame currentFrame => sprite?.getCurrentFrame();

	public float framePercent
	{
		get
		{
			float entireDuration = 0f;
			foreach (Frame frame in sprite.frames)
			{
				entireDuration += frame.duration;
			}
			return animTime / entireDuration;
		}
	}

	public Collider globalCollider
	{
		get
		{
			return _globalCollider;
		}
		set
		{
			Global.level.removeFromGridFast(this);
			_globalCollider = value;
			Global.level.addGameObjectToGrid(this);
		}
	}

	public Collider collider {
		get {
			Collider stdColl = getAllColliders().FirstOrDefault();
			if (stdColl == null) {
				return stdColl;
			}
			Collider lvColl = getTerrainCollider();
			if (lvColl != null) {
				return lvColl;
			}
			return stdColl;
		}
	}

	public Collider standartCollider => getAllColliders().FirstOrDefault();

	public Collider physicsCollider => getAllColliders().FirstOrDefault((Collider c) => !c.isTrigger);

	public void setFrameIndexSafe(int newFrameIndex)
	{
		if (sprite != null && sprite.frames.InRange(newFrameIndex))
		{
			sprite.frameIndex = newFrameIndex;
		}
	}

	public virtual List<ShaderWrapper> getShaders()
	{
		if (genericShader == null)
		{
			return null;
		}
		return new List<ShaderWrapper> { genericShader };
	}

	public virtual List<ShaderWrapper>[] getShadersArmor() {
		return null;
	}

	public bool isUnderwater()
	{
		float colliderHeight = ((globalCollider != null) ? (globalCollider.shape.maxY - globalCollider.shape.minY) : 10f);
		Sprite obj = sprite;
		if (obj != null && obj.name?.Contains("sigma2_viral_") == true)
		{
			colliderHeight = 50f;
		}
		foreach (Rect waterRect in Global.level.waterRects)
		{
			if (pos.x > waterRect.x1 && pos.x < waterRect.x2 && pos.y - colliderHeight > waterRect.y1 && pos.y < waterRect.y2)
			{
				lastWaterY = waterRect.y1;
				return true;
			}
		}
		return false;
	}

	public bool isWading()
	{
		foreach (Rect waterRect in Global.level.waterRects)
		{
			if (pos.x > waterRect.x1 && pos.x < waterRect.x2 && pos.y > waterRect.y1 && pos.y < waterRect.y2)
			{
				lastWaterY = waterRect.y1;
				return true;
			}
		}
		return false;
	}

	public Actor(string spriteName, Point pos, ushort? netId, bool ownedByLocalPlayer, bool dontAddToLevel)
	{
		this.pos = pos;
		lastGroundedPos = pos;
		prevPos = pos;
		if (Global.debug && Global.serverClient != null && netId.HasValue && Global.level.getActorByNetId(netId.Value) != null)
		{
			string netIdDump = Global.level.getNetIdDump();
			Helpers.WriteToFile("netIdDump.txt", netIdDump);
			throw new Exception("The netId " + netId + " (sprite " + spriteName + " ) was already used.");
		}
		this.netId = netId;
		this.ownedByLocalPlayer = ownedByLocalPlayer;
		vel = new Point(0f, 0f);
		useGravity = true;
		frameIndex = 0;
		frameSpeed = 1f;
		frameTime = 0f;
		name = "";
		xDir = 1;
		yDir = 1;
		grounded = false;
		zIndex = ++Global.level.autoIncActorZIndex;
		changeSprite(spriteName, resetFrame: true);
		lastNetUpdate = Global.time;
		if (!dontAddToLevel)
		{
			Global.level.addGameObject(this);
		}
		if (isWading() || isUnderwater())
		{
			waterTime = 10f;
			underwaterTime = 10f;
		}
	}

	public void createActorRpc(int playerId)
	{
		if (netId.HasValue && ownedByLocalPlayer)
		{
			byte[] xBytes = BitConverter.GetBytes(pos.x);
			byte[] yBytes = BitConverter.GetBytes(pos.y);
			byte[] netProjIdByte = BitConverter.GetBytes(netId.Value);
			List<byte> bytes = new List<byte>
			{
				(byte)netActorCreateId,
				xBytes[0],
				xBytes[1],
				xBytes[2],
				xBytes[3],
				yBytes[0],
				yBytes[1],
				yBytes[2],
				yBytes[3],
				(byte)playerId,
				netProjIdByte[0],
				netProjIdByte[1],
				(byte)(xDir + 128)
			};
			if (this is Maverick mvrk) {
				bytes.Add((byte)mvrk.commandMode);
			} else if (this is RideArmor ride) {
				bytes.Add(ride.isPilotRide ? (byte)1 : (byte)0);
			} else {
				bytes.Add(255);
			}
			Global.serverClient?.rpc(RPC.createActor, bytes.ToArray());
		}
	}

	public void changeSpriteIfDifferent(string spriteName, bool resetFrame)
	{
		if (!(sprite?.name == spriteName))
		{
			changeSprite(spriteName, resetFrame);
		}
	}

	public virtual void changeSprite(string spriteName, bool resetFrame)
	{
		string oldSpriteName = sprite?.name;
		if (spriteName == null || (sprite != null && sprite.name == spriteName) || !Global.sprites.ContainsKey(spriteName))
		{
			return;
		}
		if (sprite != null)
		{
			Global.level.removeFromGridFast(this);
		}
		int oldFrameIndex = sprite?.frameIndex ?? 0;
		float oldFrameTime = sprite?.frameTime ?? 0f;
		float oldAnimTime = sprite?.animTime ?? 0f;
		sprite = Global.sprites[spriteName].clone();
		if (this is Character chara && chara.player.isZero && reversedGravity) {
			changeGlobalColliderOnSpriteChange("zero_idle");
		} else {
			changeGlobalColliderOnSpriteChange(spriteName);
		}
		foreach (Collider hitbox in sprite.hitboxes)
		{
			hitbox.actor = this;
		}
		foreach (Frame frame in sprite.frames)
		{
			foreach (Collider hitbox2 in frame.hitboxes)
			{
				hitbox2.actor = this;
			}
		}
		if (resetFrame)
		{
			frameIndex = 0;
			frameTime = 0f;
			animTime = 0f;
		}
		else
		{
			frameIndex = oldFrameIndex;
			frameTime = oldFrameTime;
			animTime = oldAnimTime;
		}
		if (frameIndex >= sprite.frames.Count)
		{
			frameIndex = 0;
			frameTime = 0f;
			animTime = 0f;
		}
		Global.level.addGameObjectToGrid(this);
		if ((!(this is Character) && !(this is Maverick)) || !(spriteName != oldSpriteName))
		{
			return;
		}
		if (spriteName.EndsWith("_warp_in") && !Global.level.mainPlayer.readyTextOver)
		{
			Global.level.delayedActions.Add(new DelayedAction(delegate
			{
				playOverrideVoice(spriteName);
			}, 1.75f));
			return;
		}
		if (!(spriteName != "sigma_die") || !(spriteName != "sigma2_die") || !(spriteName != "sigma3_die"))
		{
			if (!visible)
			{
				return;
			}
			Character obj = this as Character;
			if (obj != null && obj.isHyperSigmaBS?.getValue() == true)
			{
				return;
			}
		}
		playOverrideVoice(spriteName);
	}

	public void playOverrideVoice(string spriteName)
	{
		int charNum = ((this is Character chr) ? chr.player.charNum : 4);
		spriteName = spriteName.Replace("_na_", "_").Replace("_bald_", "_").Replace("_notail_", "_")
			.Replace("tongue2", "tongue")
			.Replace("tongue3", "tongue")
			.Replace("tongue4", "tongue")
			.Replace("tongue5", "tongue")
			.Replace("_bk", "")
			.Replace("_mc", "")
			.Replace("_rb", "")
			.Replace("_ag", "")
			.Replace("_mb", "");
		SoundBufferWrapper matchingVoice = Helpers.getRandomMatchingVoice(Global.voiceBuffers, spriteName, charNum);
		if (matchingVoice == null && (spriteName.StartsWith("vilemk2_") || spriteName.StartsWith("vilemk5_")))
		{
			spriteName = spriteName.Replace("vilemk2_", "vile_").Replace("vilemk5_", "vile_");
			matchingVoice = Helpers.getRandomMatchingVoice(Global.voiceBuffers, spriteName, charNum);
		}
		if (matchingVoice != null)
		{
			playSound(matchingVoice);
		}
	}

	public void setzIndex(long val)
	{
		zIndex = val;
	}

	public virtual void onStart()
	{
		if (!string.IsNullOrEmpty(startSound))
		{
			playSound(startSound);
		}
	}

	public virtual void preUpdate()
	{
		collidedInFrame.Clear();
		deltaPos = pos.subtract(prevPos);
		prevPos = pos;
		if (!useFrameProjs)
		{
			return;
		}
		string spriteKey = null;
		if (sprite != null)
		{
			spriteKey = sprite.name + "_" + sprite.frameIndex;
			if (sprite.getCurrentFrame()?.hitboxes != null) {
			List<Collider> hitboxes = sprite.getCurrentFrame().hitboxes.ToList();
			hitboxes.AddRange(sprite.hitboxes);
			if (spriteFrameToProjs.ContainsKey(spriteKey) && spriteFrameToProjs[spriteKey] != null)
			{
				foreach (Projectile proj3 in spriteFrameToProjs[spriteKey])
				{
					proj3.incPos(deltaPos);
					updateProjFromHitbox(proj3);
				}
			}
			else if (hitboxes != null)
			{
				foreach (Collider hitbox in hitboxes)
				{
					Projectile proj2 = getProjFromHitboxBase(hitbox);
					if (proj2 != null)
					{
						if (!spriteFrameToProjs.ContainsKey(spriteKey) || spriteFrameToProjs[spriteKey] == null)
						{
							spriteFrameToProjs[spriteKey] = new List<Projectile>();
						}
						spriteFrameToProjs[spriteKey].Add(proj2);
					}
				}
			}
			}
		}
		foreach (string key in spriteFrameToProjs.Keys)
		{
			if (!(key != spriteKey))
			{
				continue;
			}
			if (spriteFrameToProjs[key] != null)
			{
				foreach (Projectile item in spriteFrameToProjs[key])
				{
					item.destroySelf();
				}
			}
			spriteFrameToProjs.Remove(key);
		}
		foreach (Projectile proj in globalProjs)
		{
			proj.incPos(deltaPos);
			updateProjFromHitbox(proj);
		}
		Dictionary<int, Func<Projectile>> projToCreateDict = getGlobalProjs();
		for (int i = globalProjs.Count - 1; i >= 0; i--)
		{
			if (!projToCreateDict.ContainsKey(globalProjs[i].projId))
			{
				globalProjs[i].destroySelf();
				globalProjs.RemoveAt(i);
			}
		}
		foreach (KeyValuePair<int, Func<Projectile>> kvp in projToCreateDict)
		{
			int projIdToCreate = kvp.Key;
			Func<Projectile> projFunction = kvp.Value;
			if (!globalProjs.Any((Projectile p) => p.projId == projIdToCreate))
			{
				Projectile newlyCreatedProj = projFunction();
				globalProjs.Add(newlyCreatedProj);
			}
		}
	}

	public void addGravity(ref float yVar) {
		float maxVelY = Physics.MaxFallSpeed;
		float gravity = Physics.Gravity;
		bool underwater = isUnderwater();

		if (underwater) {
			maxVelY = Physics.MaxUnderwaterFallSpeed;
			gravity *= 0.5f;
		}

		if (underwater || yVar < maxVelY) {
			yVar += Global.spf * gravity;
			if (yVar >= maxVelY) {
				yVar = maxVelY;
			}
		}
	}

	public void addGravityEX(float maxSpeedDown = Physics.MaxFallSpeed) {
		float maxSpeedUp = -Physics.MaxFallSpeed;
		float gravity = Global.level.gravity * gravityModifier * gravityWellModifier;
		bool underwater = isUnderwater();

		if (underwater) {
			maxSpeedDown = Physics.MaxUnderwaterFallSpeed;
			gravity *= 0.5f;
		}

		if (this is Character chara && chara.player.isX) {
			float bubbleCount = chara.chargedBubbles.Count;
			float modifier = 1f;
			if (!underwater) {
				modifier = (1f - 0.05f * bubbleCount);
			} else {
				modifier = (1f - 0.01f * bubbleCount);
			}
			gravity *= modifier;
		}
		if (gravity >= 0) {
			if (underwater || vel.y < maxSpeedDown) {
				vel.y += Global.spf * gravity;
				if (vel.y >= maxSpeedDown) {
					vel.y = maxSpeedDown;
				}
			}
		} else {
			if (underwater || vel.y > maxSpeedUp) {
				vel.y += Global.spf * gravity;
				if (vel.y <= maxSpeedUp) {
					vel.y = maxSpeedUp;
				}
			}
		}
	}

	public virtual void update()
	{
		if (immuneToKnockback)
		{
			stopMoving();
		}
		foreach (int key in netSounds.Keys.ToList())
		{
			if (!Global.sounds.Contains(netSounds[key]))
			{
				netSounds.Remove(key);
			}
		}
		if (!startMethodCalled)
		{
			onStart();
			startMethodCalled = true;
		}
		if (ownedByLocalPlayer && netOwner != null)
		{
			createRpcTime += Global.spf;
			if (createRpcTime > 1f)
			{
				createRpcTime = 0f;
				createActorRpc(netOwner.id);
			}
		}
		HashSet<RenderEffectType> renderEffectsToRemove = new HashSet<RenderEffectType>();
		foreach (KeyValuePair<RenderEffectType, RenderEffect> kvp in renderEffects)
		{
			kvp.Value.time -= Global.spf;
			if (kvp.Value.time <= 0f)
			{
				renderEffectsToRemove.Add(kvp.Key);
			}
		}
		foreach (RenderEffectType renderEffect in renderEffectsToRemove)
		{
			renderEffects.Remove(renderEffect);
		}
		if (!ownedByLocalPlayer && sprite != null)
		{
			frameSpeed = 0f;
			sprite.time += Global.spf;
		}
		if (ownedByLocalPlayer && sprite != null)
		{
			int oldFrameIndex = sprite.frameIndex;
			sprite?.update();
			if (sprite != null && sprite.frameIndex != oldFrameIndex)
			{
				string spriteFrameKey = sprite.name + "/" + sprite.frameIndex.ToString(
					Global.getCulture()
				);
				if (spriteFrameToSounds.ContainsKey(spriteFrameKey))
				{
					playSound(spriteFrameToSounds[spriteFrameKey], forcePlay: false, sendRpc: true);
				}
			}
		}
		bool wading = isWading();
		bool underwater = isUnderwater();


		Character chr = this as Character;
		RideArmor ra = this as RideArmor;
		float grav = Global.level.gravity * gravityModifier * gravityWellModifier;
		if (ownedByLocalPlayer) {
			float maxSpeedDown = Physics.MaxFallSpeed;
			if (this is Character chara1 &&
				chara1.isNightshadeZero() &&
				chara1.isBlackZero2() &&
				chara1.player.input.isHeld("up", chara1.player)
			) {
				maxSpeedDown = 100f;
			}
			if (useGravity && !grounded) {
				addGravityEX(maxSpeedDown);
			}

			// Move zone push.
			if (Math.Abs(xPushVel) > 5f) {
				xPushVel = Helpers.lerp(xPushVel, 0f, Global.spf * 5f);
				CollideData wall = Global.level.checkCollisionActor(this, xPushVel * Global.spf, 0f);
				if (wall != null && wall.gameObject is Wall && !wall.isGroundHit() && !wall.isCeilingHit()) {
					xPushVel = 0f;
				}
			} else if (xPushVel != 0f) {
				xPushVel = 0f;
			}

			if (Math.Abs(xFlinchPushVel) > 5f) {
				xFlinchPushVel = Helpers.lerp(xFlinchPushVel, 0f, Global.spf * 5f);
				CollideData wall = Global.level.checkCollisionActor(this, xPushVel * Global.spf, 0f);
				if (wall != null && wall.gameObject is Wall && !wall.isGroundHit() && !wall.isCeilingHit()) {
					xPushVel = 0f;
				}
			} else if (xFlinchPushVel != 0f) {
				xFlinchPushVel = 0f;
			}

			// Heavy flinch push that can cause damage.
			if (Math.Abs(xDamagerPushVel) > 5) {
				xDamagerPushVel = Helpers.lerp(xDamagerPushVel, 0f, Global.spf * 5);
				if (chr != null && Math.Abs(xDamagerPushVel) > 120) {
					CollideData wall = Global.level.checkCollisionActor(this, Math.Sign(xDamagerPushVel), 0f);
					if (wall != null && wall.gameObject is Wall && !wall.isGroundHit() && !wall.isCeilingHit()) {
						chr.applyDamage(null, null, 1, (int)NewProjIds.SelfDmg);
						chr.playSound("hurt");
						chr.addDamageText(1);
						if (chr.charState is Hurt hurtState) {
							hurtState.flinchTime = 26 * (1f / 60f);
							hurtState.stateTime = 0;
							hurtState.miniFlinchTime = 0;
						} else {
							chr.setHurt(Math.Sign(xDamagerPushVel), 26, 0, true, new Point(0, 0));
						}
						xFlinchPushVel += -xDamagerPushVel;
						xDamagerPushVel = 0;
					}
				}
			} else if (xDamagerPushVel != 0f) {
				xDamagerPushVel = 0f;
			}

			// Vertical move zone.
			if (Math.Abs(yPushVel) > 5) {
				yPushVel = Helpers.lerp(yPushVel, 0f, Global.spf * 5);
				CollideData wall = Global.level.checkCollisionActor(this, 0, yPushVel * Global.spf);
				if (wall != null && wall.gameObject is Wall && !wall.isSideWallHit()) {
					yPushVel = 0f;
				}
			} else if (yPushVel != 0f) {
				yPushVel = 0f;
			}

			if (Math.Abs(xSwingVel) > 0f)
			{
				if (chr != null)
				{
					if (chr.player.isX && (!chr.player.input.isHeld("dash", chr.player) || chr.ctfFlag != null))
					{
						xSwingVel = Helpers.lerp(xSwingVel, 0f, Global.spf * 5f);
						if (MathF.Abs(xSwingVel) < 20f)
						{
							xSwingVel = 0f;
						}
					}
					if (chr.player.input.isHeld("left", chr.player) && xSwingVel > 0f)
					{
						xSwingVel -= Global.spf * 1000f;
						if (xSwingVel < 0f)
						{
							xSwingVel = 0f;
						}
					}
					else if (chr.player.input.isHeld("right", chr.player) && xSwingVel < 0f)
					{
						xSwingVel += Global.spf * 1000f;
						if (xSwingVel > 0f)
						{
							xSwingVel = 0f;
						}
					}
				}
				CollideData wall2 = Global.level.checkCollisionActor(this, xSwingVel * Global.spf, 0f);
				if (wall2 != null && wall2.gameObject is Wall)
				{
					xSwingVel = 0f;
				}
				if (grounded)
				{
					xSwingVel = 0f;
				}
				if (Math.Abs(xSwingVel) < 5f)
				{
					xSwingVel = 0f;
				}
				if (chr != null)
				{
					if (chr.charState is UpDash || chr.charState is Hover)
					{
						xSwingVel = 0f;
					}
					if (chr.charState is Dash || chr.charState is AirDash)
					{
						xSwingVel = 0f;
					}
				}
			}
			if (!grounded && xIceVel != 0f) {
				xIceVel = 0;
			}
			if (xIceVel != 0f)
			{
				xIceVel = Helpers.lerp(xIceVel, 0f, Global.spf);
				if (MathF.Abs(xIceVel) < 1f) {
					xIceVel = 0f;
				} else {
					Point oldPos = pos;
					move(new Point(xIceVel, 0), useDeltaTime: true, useIce: false);
					if (oldPos.x == pos.x && oldPos.y == pos.y) {
						xIceVel = 0f;
					}
					pos = oldPos;
				}
			}
			if (this is RideChaser && isWading())
			{
				grounded = true;
				changePos(new Point(pos.x, lastWaterY + 1f));
				if (vel.y > 0f)
				{
					vel.y = 0f;
				}
			}
			if (this is Character)
			{
				if (xIceVel != 0) {
					move(new Point(xIceVel, 0), useDeltaTime: true, useIce: false);
				}
				move(
					vel.addxy(xFlinchPushVel + xDamagerPushVel + xPushVel + xSwingVel, yPushVel),
					useDeltaTime: true, pushIncline: false, useIce: false
				);
			}
			else if (this is Maverick maverick) {
				if (xIceVel != 0) {
					move(new Point(xIceVel, 0), useDeltaTime: true, useIce: false);
				}
				move(
					vel.addxy(xFlinchPushVel + xDamagerPushVel + xPushVel + xSwingVel, yPushVel),
					useDeltaTime: true, pushIncline: false, useIce: false
				);
			} else if (this is RideArmor rideArmor) {
				float pushVal = xFlinchPushVel;
				float pushValD = xDamagerPushVel;
				if (rideArmor.raNum == 4) {
					pushVal *= 0.625f;
					pushValD *= 0.625f;
				}
				if (xIceVel != 0) {
					move(new Point(xIceVel, 0), useDeltaTime: true, useIce: false);
				}
				move(
					vel.addxy(pushVal + pushValD + xPushVel + xSwingVel, yPushVel),
					useDeltaTime: true, pushIncline: true, useIce: false
				);
			} else if (!isStatic)
			{
				if (xtremeSpeedBuffNum >= 1) {
					move(
						vel.addxy(
							(vel.x * (0.4f * (float)xtremeSpeedBuffNum))
							+ xIceVel + xFlinchPushVel + xPushVel +
							xDamagerPushVel + xSwingVel, yPushVel
						),
						useDeltaTime: true,
						pushIncline: true,
						useIce: false
					);
				} else {
					move(
						vel.addxy(
							xIceVel + xFlinchPushVel + xPushVel +
							xDamagerPushVel + xSwingVel, yPushVel
						),
						useDeltaTime: true,
						pushIncline: true,
						useIce: false
					);
				}
			}
			float yMod = ((!reversedGravity) ? 1 : (-1));
			if (chr?.charState is VileMK2Grabbed)
			{
				grounded = false;
			}
			else if (physicsCollider != null && !isStatic && (canBeGrounded || useGravity))
			{
				float yDist = 1f;
				if (grounded)
				{
					yDist = 300f * Global.spf;
				}
				yDist *= yMod;
				List<CollideData> collideDataArray = Global.level.checkCollisionsActor(
						this, 0f, yDist, null,
						autoVel: false, checkPlatforms: true
				);
				CollideData collideData = collideData = Global.level.checkCollisionActor(this, 0f, yDist);
				bool isPlatform = false;
				//bool tooLowOnPlatform = false;

				Player currentOwner = getOwner();
				foreach (CollideData collision in collideDataArray) {
					Actor hitActor = collision?.gameObject as Actor;
					if (hitActor == null || !hitActor.isPlatform) {
						continue;
					}
					if (hitActor.platformAllianceOnly) {
						Player platformOwner = hitActor.getOwner();
						if (currentOwner != null && platformOwner != null &&
							platformOwner.alliance != currentOwner.alliance
						) {
							continue;
						}
					}
					if (hitActor is not WolfSigmaHand ||
						chr == null || chr.grounded ||
						!chr.player.input.isHeld("down", chr.player)
					) {
						if (pos.y <= hitActor.getTopY() + 10) {
							isPlatform = true;
							//tooLowOnPlatform = false;
							collideData = collision;
							break;
						}
					}
				}
				/*
				if (this is Flag && hitActor is WolfSigmaHand)
				{
					isPlatform = false;
				}
				if (tooLowOnPlatform) {
					tooLowOnPlatform = false;
					collideData = Global.level.checkCollisionActor(this, 0f, yDist);
				}
				*/
				if (collideData != null && vel.y * yMod >= 0f)
				{
					grounded = true;
					landingVelY = vel.y;
					vel.y = 0f;
					Wall hitWall = collideData.gameObject as Wall;
					if (hitWall != null && hitWall.isMoving)
					{
						move(hitWall.deltaMove, useDeltaTime: false);
					}
					else if (hitWall != null && hitWall.moveX != 0f)
					{
						if (this is RideChaser rc)
						{
							rc.addXMomentum(hitWall.moveX);
						}
						else
						{
							move(new Point(hitWall.moveX, 0f));
						}
					}
					if (isPlatform)
					{
						move((collideData.gameObject as Actor).deltaPos, useDeltaTime: false);
					}
					groundedIce = false;
					if (hitWall != null && hitWall.slippery)
					{
						groundedIce = true;
					}
					if (hitWall != null && this is Character chara && 
						chara.player.isVile && chara.player.hasModule(VileModuleIds.GlacialBeast)
					) {
						groundedIce = true;
					}	
					if (Global.level.checkCollisionActor(this, 0f, 0.05f * yMod) == null)
					{
						Point yVel = new Point(0f, yDist);
						Point? mtv = Global.level.getMtvDir(this, 0f, yDist, yVel, pushIncline: false, new List<CollideData> { collideData });
						if (mtv.HasValue)
						{
							incPos(yVel);
							incPos(mtv.Value.unitInc(0.01f));
						}
						if (this is ShotgunIceProjSled iceSled)
						{
							iceSled.increaseVel();
						}
					}
				}
				else
				{
					grounded = false;
					groundedIce = false;
				}
			}
		}
		if (this is RideChaser && isWading())
		{
			grounded = true;
			if (vel.y > 0f)
			{
				vel.y = 0f;
			}
		}
		bool isRaSpawning = ra?.isSpawning() ?? false;
		bool isChrSpawning = chr?.isSpawning() ?? false;
		if (splashable && !isChrSpawning && !isRaSpawning)
		{
			if (wading || underwater)
			{
				if (waterTime == 0f)
				{
					new Anim(new Point(pos.x, lastWaterY), "splash", 1, null, destroyOnEnd: true);
					playSound("splash");
					vel.y = 0f;
				}
				waterTime += Global.spf;
			}
			else
			{
				if (waterTime > 0f)
				{
					new Anim(new Point(pos.x, lastWaterY), "splash", 1, null, destroyOnEnd: true);
					playSound("splash");
				}
				waterTime = 0f;
			}
			if (wading && !underwater)
			{
				waterWade.visible = true;
				if (waterWade.pos.x != pos.x)
				{
					waterWade.changeSprite("wade_move", resetFrame: false);
				}
				else
				{
					waterWade.changeSprite("wade", resetFrame: false);
				}
				waterWade.pos = new Point(pos.x, lastWaterY);
			}
			else
			{
				waterWade.visible = false;
			}
			if (underwater)
			{
				underwaterTime += Global.spf;
				if (chr != null)
				{
					bubbleTime += Global.spf;
					if (bubbleTime > 1f)
					{
						bubbleTime = 0f;
						new BubbleAnim(chr.getHeadPos() ?? chr.getCenterPos(), "bubbles");
					}
				}
				if (underwaterTime < 0.5f)
				{
					bigBubbleTime -= Global.spf;
					if (bigBubbleTime <= 0f)
					{
						bigBubbleTime = 0.08f;
						List<Point> points = globalCollider?.shape.points;
						if (points != null && points.Count >= 1)
						{
							new BubbleAnim(new Point(pos.x, points[0].y), "bigbubble" + (Global.frameCount % 3 + 1));
						}
					}
				}
			}
			else
			{
				underwaterTime = 0f;
			}
		}
		if (gravityWellable)
		{
			Helpers.decrementTime(ref gravityWellTime);
			if (gravityWellTime <= 0f)
			{
				gravityWellModifier = 1f;
			}
		}
		if (!(this is CrackedWall))
		{
			foreach (CollideData trigger2 in Global.level.getTriggerList(this, 0f, 0f, null).OrderBy(delegate(CollideData trigger)
			{
				if (trigger.gameObject is GenericMeleeProj && trigger.otherCollider.flag == 3 && (trigger.otherCollider.originalSprite == "sigma_block" || trigger.otherCollider.originalSprite == "zero_block"))
				{
					return 0;
				}
				string originalSprite = trigger.otherCollider.originalSprite;
				if (originalSprite != null && originalSprite.StartsWith("sigma3_kaiser") && trigger.otherCollider.name == "head")
				{
					return 0;
				}
				return (!(trigger.gameObject is GenericMeleeProj) || trigger.otherCollider.flag != 3 || !(trigger.otherCollider.originalSprite == "drdoppler_absorb")) ? 1 : 0;
			}).ToList())
			{
				registerCollision(trigger2);
			}
		}

		for (int i = 0; i < damageHistory.Count - 1; i++) {
			if (Global.time - damageHistory[i].time > 15f && (damageHistory.Count > 1 || Global.level.isTraining())) {
				damageHistory.RemoveAt(i);
				i--;
			}
		}
	}

	public float getTopY()
	{
		Collider collider = this.standartCollider;
		float cy = 0f;
		if (sprite.alignment == "topleft")
		{
			cy = 0f;
		}
		else if (sprite.alignment == "topmid")
		{
			cy = 0f;
		}
		else if (sprite.alignment == "topright")
		{
			cy = 0f;
		}
		else if (sprite.alignment == "midleft")
		{
			cy = 0.5f;
		}
		else if (sprite.alignment == "center")
		{
			cy = 0.5f;
		}
		else if (sprite.alignment == "midright")
		{
			cy = 0.5f;
		}
		else if (sprite.alignment == "botleft")
		{
			cy = 1f;
		}
		else if (sprite.alignment == "botmid")
		{
			cy = 1f;
		}
		else if (sprite.alignment == "botright")
		{
			cy = 1f;
		}
		return pos.y - collider.shape.getRect().h() * cy;
	}

	public float getYMod()
	{
		if (reversedGravity)
		{
			return -1f;
		}
		return 1f;
	}

	public void reverseGravity()
	{
		vel = new Point(0f, 0f);
		gravityModifier *= -1f;
		reversedGravity = !reversedGravity;
		yScale *= -1f;
	}

	public bool shouldDraw()
	{
		if (!visible)
		{
			return false;
		}
		if (this is Character character)
		{
			/*if (character.isStealthModeSynced() && character.isInvisibleEnemy())
			{
				return false;
			}*/
			if (character.isCStingInvisibleGraphics() && character.cStingPaletteTime % 3f == 0f)
			{
				return false;
			}
			if (character.isInvulnBS.getValue() && Global.level.frameCount % 4 < 2)
			{
				return false;
			}
		}
		if (this is Maverick maverick && maverick.invulnTime > 0f && Global.level.frameCount % 4 < 2)
		{
			return false;
		}
		return true;
	}

	public void getKillerAndAssister(
		Player ownPlayer,
		ref Player killer, ref Player assister,
		ref int? weaponIndex, ref int? assisterProjId, ref int? assisterWeaponId
	) {
		getKillerAndAssister(
			ownPlayer, damageHistory,
			ref killer, ref assister,
			ref weaponIndex, ref assisterProjId,
			ref assisterWeaponId
		);
	}

	public static void getKillerAndAssister(
		Player ownPlayer, List<DamageEvent> damageHistory,
		ref Player killer, ref Player assister,
		ref int? weaponIndex, ref int? assisterProjId, ref int? assisterWeaponId
	) {
		if (damageHistory.Count > 0) {
			for (int j = damageHistory.Count - 1; j >= 0; j--) {
				DamageEvent lastAttacker = damageHistory[j];
				if (!lastAttacker.envKillOnly || !weaponIndex.HasValue) { // && Global.time - lastAttacker.time <= 10f
					killer = lastAttacker.attacker;
					if (!weaponIndex.HasValue) {
						weaponIndex = lastAttacker.weapon;
					}
					break;
				}
			}
		}
		if (damageHistory.Count <= 0) {
			return;
		}
		for (int i = damageHistory.Count - 1; i >= 0; i--) {
			DamageEvent secondLastAttacker = damageHistory[i];
			if (secondLastAttacker.attacker == killer) {
				continue;
			}
			if (killer != ownPlayer) {
				if ((secondLastAttacker.envKillOnly && weaponIndex.HasValue) || Damager.unassistable(secondLastAttacker.projId) || Global.time - secondLastAttacker.time > 2f) {
					continue;
				}
			} else if (Global.time - secondLastAttacker.time > 10f) {
				continue;
			}
			assister = secondLastAttacker.attacker;
			assisterProjId = secondLastAttacker.projId;
			assisterWeaponId = secondLastAttacker.weapon;
			if (!weaponIndex.HasValue) {
				weaponIndex = secondLastAttacker.weapon;
			}
		}
	}

	public bool isDefenderFavored()
	{
		if (Global.isOffline)
		{
			return false;
		}
		if (netcodeOverride.HasValue)
		{
			if (netcodeOverride == NetcodeModel.FavorDefender)
			{
				return true;
			}
			return false;
		}
		if (this is Character chr)
		{
			return chr.player?.isDefenderFavored ?? false;
		}
		if (netOwner != null)
		{
			return netOwner.isDefenderFavored;
		}
		if (this is Projectile proj)
		{
			return proj.owner?.isDefenderFavored ?? false;
		}
		return false;
	}

	public bool isDefenderFavoredAndOwner()
	{
		if (isDefenderFavored())
		{
			return ownedByLocalPlayer;
		}
		return false;
	}

	public bool isRunByLocalPlayer()
	{
		if (Global.isOffline)
		{
			return true;
		}
		if (!isDefenderFavored())
		{
			if (!ownedByLocalPlayer)
			{
				return false;
			}
		}
		else if (ownedByLocalPlayer)
		{
			return false;
		}
		return true;
	}

	public virtual void postUpdate()
	{
	}

	public void moveToPosThenDestroy(Point destroyPos, float speed)
	{
		destroyPosSet = true;
		vel = pos.directionToNorm(destroyPos).times(speed);
		float distToDestroyPos = pos.distanceTo(destroyPos);
		maxDestroyTime = Math.Max(distToDestroyPos / speed, 0.1f);
		if (maxDestroyTime <= 0f)
		{
			maxDestroyTime = 1f;
		}
	}

	public void netUpdate()
	{
		if (!netId.HasValue)
		{
			return;
		}
		if (destroyPosSet)
		{
			destroyPosTime += Global.spf;
			this.incPos(vel.times(Global.spf));
			if (destroyPosTime > maxDestroyTime)
			{
				destroySelf();
			}
			return;
		}
		if (ownedByLocalPlayer)
		{
			if (Global.level.isSendMessageFrame())
			{
				sendActorNetData();
			}
			return;
		}
		if (Global.time - lastNetUpdate > 5f && cleanUpOnNoResponse())
		{
			destroySelf(null, null, disableRpc: true);
			return;
		}
		Point netPos = pos;
		if (netXPos.HasValue)
		{
			netPos.x = netXPos.Value;
		}
		if (netYPos.HasValue)
		{
			netPos.y = netYPos.Value;
		}
		Point incPos = netPos.subtract(pos).times(0.5f);
		Point framePos = pos.add(incPos);
		if (pos.distanceTo(framePos) > 0.001f && !stopSyncingNetPos)
		{
			changePos(framePos);
		}
		int spriteIndex = Global.spriteNames.IndexOf(sprite.name);
		if (netSpriteIndex.HasValue && netSpriteIndex != spriteIndex)
		{
			int index = netSpriteIndex.Value;
			if (index >= 0 && index < Global.spriteNames.Count)
			{
				string spriteName = Global.spriteNames[index];
				changeSprite(spriteName, resetFrame: true);
			}
		}
		if (netFrameIndex.HasValue && frameIndex != netFrameIndex && netFrameIndex >= 0 && netFrameIndex < sprite.frames.Count)
		{
			frameIndex = netFrameIndex.Value;
		}
		if (netXDir.HasValue && xDir != netXDir)
		{
			xDir = netXDir.Value;
		}
		if (netYDir.HasValue && yDir != netYDir)
		{
			yDir = netYDir.Value;
		}
		if (netAngle.HasValue && netAngle != lastAngle)
		{
			angle = netAngle;
		}
	}

	public bool isRollingShield()
	{
		return this is RollingShieldProj;
	}

	public virtual void render(float x, float y)
	{
		if (sprite == null || currentFrame == null)
		{
			return;
		}
		float offsetX = (float)xDir * currentFrame.offset.x;
		float offsetY = (float)yDir * currentFrame.offset.y;
		Point alignOffset = sprite.getAlignOffset(frameIndex, xDir, yDir);
		float rx = pos.x + alignOffset.x;
		float ry = pos.y + alignOffset.y;
		Rect rect = new Rect(rx, ry, rx + currentFrame.rect.w(), ry + currentFrame.rect.h());
		Rect camRect = new Rect(Global.level.camX, Global.level.camY, Global.level.camX + (float)Global.viewScreenW, Global.level.camY + (float)Global.viewScreenH);
		if (rect.overlaps(camRect))
		{
			float drawX = pos.x + x + offsetX;
			float drawY = pos.y + y + offsetY;
			if (customAngleRendering)
			{
				renderFromAngle(x, y);
			}
			else
			{
				sprite.draw(frameIndex,
					drawX, drawY, xDir, yDir,
					getRenderEffectSet(), alpha,
					xScale, yScale,
					zIndex, getShaders(),
					angle.GetValueOrDefault(), this,
					armorShaders: getShadersArmor()
				);
			}
			renderHitboxes();
		}
	}

	public void commonHealLogic(Player healer, float healAmount, float currentHealth, float maxHealth, bool drawHealText)
	{
		if (!drawHealText || !ownedByLocalPlayer)
		{
			return;
		}
		float reportAmount = Helpers.clampMax(healAmount, maxHealth - currentHealth);
		if (reportAmount == 0f)
		{
			bool hasSubtankCapacity = false;
			if (this is Character chr && chr.player.hasSubtankCapacity())
			{
				hasSubtankCapacity = true;
			}
			if (this is Maverick maverick && maverick.player.hasSubtankCapacity())
			{
				hasSubtankCapacity = true;
			}
			if (hasSubtankCapacity)
			{
				RPC.playSound.sendRpc("subtankFill", netId);
			}
		}
		else
		{
			healer.creditHealing(reportAmount);
			addDamageTextHelper(healer, 0f - reportAmount, 16f, sendRpc: true);
		}
	}

	public void addDamageTextHelper(Player attacker, float damage, float maxHealth, bool sendRpc)
	{
		if (attacker != null)
		{
			float reportDamage = Helpers.clampMax(damage, maxHealth);
			if (attacker.isMainPlayer)
			{
				addDamageText(reportDamage);
			}
			else if (ownedByLocalPlayer && sendRpc)
			{
				RPC.addDamageText.sendRpc(attacker.id, netId, reportDamage);
			}
		}
	}

	public void addDamageText(float damage)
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
		string text = "-" + damage;
		bool isHeal = false;
		if (damage < 0f)
		{
			text = "+" + damage * -1f;
			isHeal = true;
		}
		damageTexts.Add(new DamageText(text, 0f, pos, new Point(xOff, yOff), isHeal));
	}

	public void renderDamageText(float yOff)
	{
		for (int i = damageTexts.Count - 1; i >= 0; i--)
		{
			DamageText dt = damageTexts[i];
			dt.time += Global.spf;
			if (dt.time > 0.75f)
			{
				damageTexts.RemoveAt(i);
			}
			float textPosX = dt.pos.x;
			float textPosY = dt.pos.y - yOff - dt.time * 60f;
			Color col = new Color(byte.MaxValue, 32, 32, (byte)(255f - dt.time * 0f * 255f));
			Color outlineCol = new Color(Helpers.DarkBlue.R, Helpers.DarkBlue.G, Helpers.DarkBlue.B, (byte)(255f - dt.time * 0f * 255f));
			if (dt.isHeal)
			{
				col = new Color(32, byte.MaxValue, 32, (byte)(255f - dt.time * 0f * 255f));
				outlineCol = new Color(Helpers.DarkBlue.R, Helpers.DarkBlue.G, Helpers.DarkBlue.B, (byte)(255f - dt.time * 0f * 255f));
			}
			DrawWrappers.DrawText(dt.text, dt.offset.x + textPosX, dt.offset.y + textPosY, Alignment.Center, outline: true, 0.75f, col, outlineCol, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
		}
	}

	public virtual void renderHUD()
	{
	}

	public HashSet<RenderEffectType> getRenderEffectSet()
	{
		HashSet<RenderEffectType> renderEffectSet = new HashSet<RenderEffectType>();
		foreach (KeyValuePair<RenderEffectType, RenderEffect> kvp in renderEffects)
		{
			if (!kvp.Value.isFlashing())
			{
				renderEffectSet.Add(kvp.Key);
			}
		}
		return renderEffectSet;
	}

	public virtual void renderFromAngle(float x, float y)
	{
		sprite.draw(0, pos.x + x, pos.y + y, 1, 1, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
	}

	public bool isAnimOver()
	{
		if (frameIndex == sprite.frames.Count - 1)
		{
			return frameTime >= currentFrame.duration;
		}
		return false;
	}

	public void takeOwnership()
	{
		ownedByLocalPlayer = true;
		frameSpeed = 1f;
	}

	public void addRenderEffect(RenderEffectType type, float flashTime = 0f, float time = float.MaxValue)
	{
		if (!renderEffects.ContainsKey(type))
		{
			renderEffects[type] = new RenderEffect(type, flashTime, time);
		}
	}

	public void removeRenderEffect(RenderEffectType type)
	{
		renderEffects.Remove(type);
	}

	public bool cleanUpOnNoResponse()
	{
		if (!(this is Anim) && !(this is Projectile))
		{
			return this is RaySplasherTurret;
		}
		return true;
	}

	public bool cleanUpOnPlayerLeave()
	{
		if (!(this is Maverick) && !(this is RideArmor) && !(this is WolfSigmaHand))
		{
			return this is WolfSigmaHead;
		}
		return true;
	}

	public virtual void onDestroy()
	{
		if (netId.HasValue && netOwner != null)
		{
			Global.level.recentlyDestroyedNetActors[netId.Value] = 0f;
		}
	}

	public virtual void destroySelf(string spriteName = null, string fadeSound = null, bool disableRpc = false, bool doRpcEvenIfNotOwned = false, bool favorDefenderProjDestroy = false, Point? spriteOffset = null)
	{
		if (this is Flag || this is FlagPedestal || this is ControlPoint || this is VictoryPoint || destroyed)
		{
			return;
		}
		destroyed = true;
		onDestroy();
		Global.level.removeGameObject(this);
		if (spriteName != null)
		{
			Anim anim = new Anim(
				spriteOffset != null ? spriteOffset.Value + pos : getCenterPos(),
				spriteName, xDir,
				null, destroyOnEnd: true
			);
			if (spriteName != "explosion")
			{
				anim.angle = angle;
				if (anim.angle.HasValue)
				{
					anim.xDir = 1;
				}
			}
			anim.xScale = xScale;
			anim.yScale = yScale;
		}
		if (fadeSound != null)
		{
			playSound(fadeSound);
		}
		if (!(this is Character) && (ownedByLocalPlayer || doRpcEvenIfNotOwned) && netId.HasValue && !disableRpc)
		{
			float speed = vel.magnitude;
			if (speed == 0f)
			{
				speed = deltaPos.magnitude / Global.spf;
			}
			RPC.destroyActor.sendRpc(netId.Value, (ushort)Global.spriteNames.IndexOf(spriteName), (ushort)Global.soundNames.IndexOf(fadeSound), pos, favorDefenderProjDestroy, speed);
		}
		if (_waterWade != null)
		{
			_waterWade.destroySelf();
		}
		foreach (List<Projectile> value in spriteFrameToProjs.Values)
		{
			foreach (Projectile item in value)
			{
				item?.destroySelf();
			}
		}
		foreach (Projectile globalProj in globalProjs)
		{
			globalProj?.destroySelf();
		}
		destroyMusicSource();
	}

	public void shakeCamera(bool sendRpc = false)
	{
		float dist = Global.level.getSoundListenerOrigin().distanceTo(pos);
		float distFactor = (ownedByLocalPlayer ? (float)Global.screenW : 74.5f);
		float percent = Helpers.clamp01(1f - dist / distFactor);
		Global.level.shakeY = percent * 0.2f;
		if (sendRpc)
		{
			RPC.actorToggle.sendRpc(netId, RPCActorToggleType.ShakeCamera);
		}
	}

	public float getSoundVolume()
	{
		if (Global.level == null || Global.level.is1v1())
		{
			return 100f * Options.main.soundVolume;
		}
		float dist = Global.level.getSoundListenerOrigin().distanceTo(pos);
		return Helpers.clamp((1f - dist / (float)Global.screenW) * 100f * Options.main.soundVolume, 0f, 100f);
	}

	public Point getSoundPos()
	{
		Point originPoint = Global.level.getSoundListenerOrigin();
		float x = (pos.x - originPoint.x) / (float)Global.halfScreenW;
		float yPos = (pos.y - originPoint.y) / (float)Global.halfScreenH;
		return new Point(x, yPos);
	}

	public SoundWrapper playSound(string soundKey, bool forcePlay = false, bool sendRpc = false)
	{
		if (!Global.soundBuffers.ContainsKey(soundKey))
		{
			return null;
		}
		return playSound(Global.soundBuffers[soundKey], forcePlay, sendRpc);
	}

	public SoundWrapper createSoundWrapper(SoundBufferWrapper soundBuffer, int? charNum)
	{
		if (charNum.HasValue)
		{
			string charName = ((charNum.Value == 0) ? "mmx" : ((charNum.Value == 1) ? "zero" : ((charNum.Value == 2) ? "vile" : ((charNum.Value != 3) ? "sigma" : "axl"))));
			SoundBufferWrapper overrideSoundBuffer = Global.charSoundBuffers.GetValueOrDefault(soundBuffer.soundKey + "." + charName);
			if (overrideSoundBuffer != null)
			{
				return new SoundWrapper(overrideSoundBuffer, this);
			}
		}
		return new SoundWrapper(soundBuffer, this);
	}

	public SoundWrapper playSound(SoundBufferWrapper soundBuffer, bool forcePlay = false, bool sendRpc = false)
	{
		Dictionary<string, List<float>> recentClipCount = Global.level.recentClipCount;
		if (recentClipCount.ContainsKey(soundBuffer.soundKey) && recentClipCount[soundBuffer.soundKey].Count > 1 && !forcePlay)
		{
			return null;
		}
		if (!recentClipCount.ContainsKey(soundBuffer.soundKey))
		{
			recentClipCount[soundBuffer.soundKey] = new List<float>();
		}
		if (getSoundVolume() > 0f)
		{
			recentClipCount[soundBuffer.soundKey].Add(0f);
		}
		int? charNum = null;
		if (this is Character || this is Maverick)
		{
			charNum = ((this is Character chr) ? chr.player.charNum : 4);
		}
		SoundWrapper soundWrapper = createSoundWrapper(soundBuffer, charNum);
		soundWrapper.play();
		if (charNum.HasValue && soundBuffer.soundPool != SoundPool.Voice)
		{
			SoundBufferWrapper matchingVoice = Helpers.getRandomMatchingVoice(Global.voiceBuffers, soundBuffer.soundKey, charNum.Value);
			if (matchingVoice != null)
			{
				playSound(matchingVoice);
			}
		}
		if (sendRpc && ownedByLocalPlayer)
		{
			RPC.playSound.sendRpc(soundBuffer.soundKey, netId);
		}
		return soundWrapper;
	}

	public bool withinX(Actor other, float amount)
	{
		return Math.Abs(pos.x - other.pos.x) <= amount;
	}

	public bool withinY(Actor other, float amount)
	{
		return Math.Abs(pos.y - other.pos.y) <= amount;
	}

	public bool isFacing(Actor other)
	{
		if (!(pos.x < other.pos.x) || xDir != 1)
		{
			if (pos.x >= other.pos.x)
			{
				return xDir == -1;
			}
			return false;
		}
		return true;
	}

	public virtual Point getCenterPos()
	{
		if (standartCollider == null)
		{
			return pos;
		}
		Rect? rect = standartCollider.shape.getNullableRect();
		if (!rect.HasValue)
		{
			return pos;
		}
		if (sprite.alignment.Contains("bot"))
		{
			return pos.addxy(0f, (0f - rect.Value.h()) / 2f);
		}
		return pos;
	}

	public void breakFreeze(Player player, Point? pos = null, bool sendRpc = false)
	{
		if (!pos.HasValue)
		{
			pos = getCenterPos();
		}
		if (!player.ownedByLocalPlayer)
		{
			sendRpc = false;
		}
		Anim.createGibEffect("shotgun_ice_break", pos.Value, player, GibPattern.Radial, 100f, 200f, 0f, 25f, sendRpc);
		playSound("iceBreak", forcePlay: false, sendRpc);
	}

	public void updateProjectileCooldown() {
		foreach (string key2 in projectileCooldown.Keys) {
			string projName2 = key2;
			float cooldown2 = projectileCooldown[key2];
			if (cooldown2 > 0f) {
				projectileCooldown[projName2] = Helpers.clampMin(cooldown2 - Global.spf, 0f);
			}
		}
		foreach (int key in flinchCooldown.Keys) {
			int projName = key;
			float cooldown = flinchCooldown[key];
			if (cooldown > 0f) {
				flinchCooldown[projName] = Helpers.clampMin(cooldown - Global.spf, 0f);
			}
		}
		foreach (string key in grabHitCooldown.Keys) {
			if (grabHitCooldown[key] > 0) {
				grabHitCooldown[key] -= Global.spf;
				if (grabHitCooldown[key] <= 0) {
					grabHitCooldown[key] = 0;
				}
			}
		}
	}

	public void turnToPos(Point lookPos)
	{
		if (lookPos.x == pos.x) {
			return;
		}
		else if (lookPos.x > pos.x)
		{
			xDir = 1;
		}
		else
		{
			xDir = -1;
		}
	}

	public void turnToInput(Input input, Player player)
	{
		int newXDir = 0;
		if (input.isHeld("left", player))
		{
			newXDir--;
		}
		if (input.isHeld("right", player))
		{
			newXDir++;
		}
		if (newXDir != 0) {
			xDir = newXDir;
		}
	}

	public void stopMoving()
	{
		xIceVel = 0f;
		xPushVel = 0f;
		xSwingVel = 0f;
		vel.x = 0f;
		vel.y = 0f;
	}

	public void stopMovingWeak(){
		xSwingVel = 0f;
		vel.x = 0f;
		vel.y = 0f;
	}

	public void unstickFromGround()
	{
		useGravity = false;
		grounded = false;
		vel.y = -1f;
	}

	public bool stopCeiling()
	{
		if (vel.y < 0f && Global.level.checkCollisionActor(this, 0f, -1f) != null)
		{
			vel.y = 0f;
			return true;
		}
		return false;
	}

	public Point getPoiOrigin()
	{
		if (!reversedGravity)
		{
			return pos;
		}
		if (this is MagnaCentipede ms)
		{
			return pos.addxy(0f, 0f - ms.height);
		}
		if (reversedGravity && this is Character chara && chara.player.isZero) {
			Point retVal = pos.clone();
			retVal.y = pos.y - reversedGravityOffset;
			return retVal;
		}
		return pos;
	}

	public Point getPOIPos(Point poi)
	{
		return getPoiOrigin().addxy(poi.x * (float)xDir * xScale, poi.y * yScale);
	}

	public Point getFirstPOIOrDefault(int index = 0)
	{
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			Point poi = sprite.getCurrentFrame().POIs[index];
			return getPoiOrigin().addxy(poi.x * (float)xDir * xScale, poi.y * yScale);
		}
		return getCenterPos();
	}

	public Point getFirstPOIOrDefault(string tag, int? frameIndex = null)
	{
		Frame frame = ((!frameIndex.HasValue) ? sprite?.getCurrentFrame() : sprite?.frames?[frameIndex.Value]);
		if (frame != null && frame.POIs?.Count > 0)
		{
			int poiIndex = frame.POITags.FindIndex((string t) => t == tag);
			if (poiIndex >= 0)
			{
				Point poi = frame.POIs[poiIndex];
				return getPoiOrigin().addxy(poi.x * (float)xDir * xScale, poi.y * yScale);
			}
		}
		return getCenterPos();
	}

	public Point? getFirstPOI(int index = 0)
	{
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			Point poi = sprite.getCurrentFrame().POIs[index];
			return getPoiOrigin().addxy(poi.x * (float)xDir * xScale, poi.y * yScale);
		}
		return null;
	}

	public Point? getPoiNum(int arg)
	{
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > arg)
		{
			Point poi = sprite.getCurrentFrame().POIs[arg];
			return pos.addxy(poi.x * (float)xDir, poi.y);
		}
		return null;
	}

	public Point? getFirstPOI(string tag)
	{
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			int poiIndex = sprite.getCurrentFrame().POITags.FindIndex((string t) => t == tag);
			if (poiIndex >= 0)
			{
				Point poi = sprite.getCurrentFrame().POIs[poiIndex];
				return getPoiOrigin().addxy(poi.x * (float)xDir * xScale, poi.y * yScale);
			}
		}
		return null;
	}

	public Point? getFirstPOIOffsetOnly(int index = 0)
	{
		Sprite obj = sprite;
		if (obj != null && obj.getCurrentFrame()?.POIs?.Count > 0)
		{
			return sprite.getCurrentFrame().POIs[index];
		}
		return null;
	}

	public Point getFtdPredictedPos()
	{
		if (netOwner == null)
		{
			return pos;
		}
		float pingSeconds = (float)(netOwner.ping.GetValueOrDefault() + Global.level.mainPlayer.ping.GetValueOrDefault()) / 1000f;
		return pos.add(deltaPos.times(pingSeconds / Global.spf));
	}

	public void addMusicSource(string musicName, Point worldPos, bool moveWithActor)
	{
		MusicWrapper ms = Global.musics[musicName].clone();
		ms.musicSourcePos = worldPos;
		ms.musicSourceActor = this;
		ms.volume = 0f;
		ms.moveWithActor = moveWithActor;
		ms.play();
		Global.level.musicSources.Add(ms);
		musicSource = ms;
	}

	public void destroyMusicSource()
	{
		if (musicSource != null)
		{
			Global.level.musicSources.Remove(musicSource);
			musicSource.destroy();
			musicSource = null;
		}
	}

	public float getDistFromGround()
	{
		CollideData ground = Global.level.raycast(pos, pos.addxy(0f, 1000f), new List<Type> { typeof(Wall) });
		if (ground != null)
		{
			return MathF.Abs(pos.y - ground.hitData.hitPoint.Value.y);
		}
		return -1f;
	}

	public void moveWithMovingPlatform()
	{
		if (!Global.level.hasMovingPlatforms)
		{
			isStatic = true;
		}
		foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, 1f, null, typeof(Wall), typeof(MovingPlatform)))
		{
			if (trigger?.gameObject is Wall hitWall && hitWall.isMoving)
			{
				move(hitWall.deltaMove, useDeltaTime: false);
				break;
			}
		}
	}

	public void deductLabelY(float amount)
	{
		currentLabelY -= amount;
	}

	public void drawFuelMeter(float healthPct, float sx, float sy)
	{
		float healthBarInnerWidth = 30f;
		Color color = default(Color);
		float width = Helpers.clampMax(MathF.Ceiling(healthBarInnerWidth * healthPct), healthBarInnerWidth);
		if ((double)healthPct > 0.66)
		{
			color = Color.Green;
		}
		else if ((double)healthPct <= 0.66 && (double)healthPct >= 0.33)
		{
			color = Color.Yellow;
		}
		else if ((double)healthPct < 0.33)
		{
			color = Color.Red;
		}
		DrawWrappers.DrawRect(pos.x - 47f + sx, pos.y - 16f + sy, pos.x - 42f + sx, pos.y + 16f + sy, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
		DrawWrappers.DrawRect(pos.x - 46f + sx, pos.y + 15f - width + sy, pos.x - 43f + sx, pos.y + 15f + sy, filled: true, color, 0f, 999999L);
	}

	public CollideData getHitWall(float x, float y)
	{
		List<CollideData> hits = Global.level.checkCollisionsActor(this, x, y, null, autoVel: false, returnOne: false, checkPlatforms: true);
		CollideData bestWall = hits.FirstOrDefault((CollideData h) => h.gameObject is Wall wall && !wall.collider.isClimbable);
		if (bestWall != null)
		{
			return bestWall;
		}
		return hits.FirstOrDefault();
	}

	public void setRaColorShader()
	{
		if (sprite.name == "neutralra_pieces")
		{
			genericShader = Helpers.cloneGenericPaletteShader("paletteChimera");
			genericShader?.SetUniform("palette", 1);
		}
		else if (sprite.name == "kangaroo_pieces")
		{
			genericShader = Helpers.cloneGenericPaletteShader("paletteKangaroo");
			genericShader?.SetUniform("palette", 1);
		}
		else if (sprite.name == "hawk_pieces")
		{
			genericShader = Helpers.cloneGenericPaletteShader("paletteHawk");
			genericShader?.SetUniform("palette", 1);
		}
		else if (sprite.name == "frog_pieces")
		{
			genericShader = Helpers.cloneGenericPaletteShader("paletteFrog");
			genericShader?.SetUniform("palette", 1);
		}
	}

	public void changeGlobalColliderWithoutGridChange(Collider newGlobalCollider)
	{
		_globalCollider = newGlobalCollider;
	}

	public void changeGlobalCollider(List<Point> newPoints)
	{
		Global.level.removeFromGridFast(this);
		_globalCollider._shape.points = newPoints;
		Global.level.addGameObjectToGrid(this);
	}

	public Shape? getAllCollidersShape()
	{
		List<Collider> allColliders = getAllColliders();
		if (allColliders.Count == 0)
		{
			return null;
		}
		if (allColliders.Count == 1)
		{
			return allColliders[0].shape;
		}
		bool found = false;
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;
		foreach (Collider item in allColliders)
		{
			foreach (Point point in item.shape.points)
			{
				if (point.x < minX)
				{
					minX = point.x;
				}
				if (point.x > maxX)
				{
					maxX = point.x;
				}
				if (point.y < minY)
				{
					minY = point.y;
				}
				if (point.y > maxY)
				{
					maxY = point.y;
				}
				found = true;
			}
		}
		if (!found)
		{
			return null;
		}
		return new Rect(minX, minY, maxX, maxY).getShape();
	}

	public virtual List<Collider> getAllColliders()
	{
		List<Collider> colliders = new List<Collider>();
		if (globalCollider != null)
		{
			colliders.Add(globalCollider);
		}
		if (sprite != null)
		{
			foreach (Collider collider2 in sprite.hitboxes)
			{
				colliders.Add(collider2);
			}
		}
		if (currentFrame != null)
		{
			foreach (Collider collider in currentFrame.hitboxes)
			{
				colliders.Add(collider);
			}
			return colliders;
		}
		return colliders;
	}

	public void renderHitboxes()
	{
		if (!Global.showHitboxes)
		{
			return;
		}
		bool hasNonAttackColider = false;
		foreach (Collider allCollider in getAllColliders())
		{
			Color hitboxColor = new Color(173, 216, 230, 128);
			if (allCollider.isAttack())
			{
				hitboxColor = new Color(byte.MaxValue, 0, 0, 128);
			} else {
				hasNonAttackColider = true;
			}
			DrawWrappers.DrawPolygon(allCollider.shape.points, hitboxColor, fill: true, zIndex + 1);
		}
		if (hasNonAttackColider) {
			Collider terrainCollider = getTerrainCollider();
			if (terrainCollider == null) {
				return;
			}
			DrawWrappers.DrawPolygon(
				terrainCollider.shape.points,
				new Color(178, 0, 216, 200),
				fill: false, zIndex + 1, true
			);
		}
	}

	public void registerCollision(CollideData collideData)
	{
		Tuple<Collider, Collider> tuple = new Tuple<Collider, Collider>(collideData.myCollider, collideData.otherCollider);
		if (!collidedInFrame.Contains(tuple))
		{
			collidedInFrame.Add(tuple);
			onCollision(collideData);
		}
	}

	public virtual void onCollision(CollideData other)
	{
	}

	public virtual Collider getGlobalCollider()
	{
		return null;
	}

	public virtual Collider getTerrainCollider() {
		return null;
	}

	public void changeGlobalColliderOnSpriteChange(string newSpriteName)
	{
		if (spriteToColliderMatch(newSpriteName, out var overrideGlobalCollider))
		{
			changeGlobalColliderWithoutGridChange(overrideGlobalCollider);
		}
		else
		{
			changeGlobalColliderWithoutGridChange(getGlobalCollider());
		}
	}

	public bool spriteToColliderMatch(string spriteName, out Collider overrideGlobalCollider)
	{
		int underscorePos = spriteName.IndexOf('_');
		if (underscorePos >= 0)
		{
			spriteName = spriteName.Substring(underscorePos + 1);
		}
		foreach (KeyValuePair<string, Collider> kvp in spriteToCollider)
		{
			string spriteKey = kvp.Key;
			Collider colliderValue = kvp.Value;
			if (spriteKey.Contains("*"))
			{
				spriteKey = spriteKey.Replace("*", "");
				if (spriteName.StartsWith(spriteKey))
				{
					overrideGlobalCollider = colliderValue;
					return true;
				}
			}
			else if (spriteName == spriteKey)
			{
				overrideGlobalCollider = colliderValue;
				return true;
			}
		}
		overrideGlobalCollider = null;
		return false;
	}

	public virtual Dictionary<int, Func<Projectile>> getGlobalProjs()
	{
		return new Dictionary<int, Func<Projectile>>();
	}

	public virtual Projectile getProjFromHitboxBase(Collider hitbox)
	{
		Point centerPoint = hitbox.shape.getRect().center();
		Projectile proj = getProjFromHitbox(hitbox, centerPoint);
		if (proj != null)
		{
			proj.hitboxActor = this;
			proj.globalCollider = hitbox.clone();
		}
		return proj;
	}

	public virtual Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		return null;
	}

	public virtual void updateProjFromHitbox(Projectile proj)
	{
	}

	public void incPos(Point amount)
	{
		Global.level.removeFromGridFast(this);
		pos.inc(amount);
		Global.level.addGameObjectToGrid(this);
	}

	public void changePos(Point newPos)
	{
		Global.level.removeFromGridFast(this);
		pos = newPos;
		Global.level.addGameObjectToGrid(this);
	}

	public CollideData sweepTest(Point offset)
	{
		Point inc = offset.clone();
		CollideData collideData = Global.level.checkCollisionActor(this, inc.x, inc.y);
		if (collideData != null)
		{
			return collideData;
		}
		return null;
	}

	public void moveToPos(Point dest, float speed)
	{
		move(pos.directionToNorm(dest).times(speed));
	}

	public void moveToXPos(Point dest, float speed)
	{
		Point dir = pos.directionToNorm(dest);
		dir.y = 0f;
		move(dir.times(speed));
	}

	public bool tryMoveExact(Point amount, out CollideData hit)
	{
		hit = Global.level.checkCollisionActor(this, amount.x, amount.y);
		if (hit != null)
		{
			return false;
		}
		move(amount, useDeltaTime: false);
		return true;
	}

	public bool tryMove(Point amount, out CollideData hit)
	{
		hit = Global.level.checkCollisionActor(this, amount.x * Global.spf * 2f, amount.y * Global.spf * 2f);
		if (hit != null)
		{
			return false;
		}
		move(amount);
		return true;
	}

	public void moveMaxDist(Point amount, Point origin, float maxDist)
	{
		move(amount);
		float xDiff = pos.x - origin.x;
		float yDiff = pos.y - origin.y;
		if (MathF.Abs(xDiff) > maxDist)
		{
			changePos(new Point(origin.x + maxDist * (float)MathF.Sign(xDiff), pos.y));
		}
		if (MathF.Abs(yDiff) > maxDist)
		{
			changePos(new Point(pos.x, origin.y + maxDist * (float)MathF.Sign(yDiff)));
		}
	}

	public void move(Point amount, bool useDeltaTime = true, bool pushIncline = true, bool useIce = true, MoveClampMode clampMode = MoveClampMode.None)
	{
		float times = (useDeltaTime ? Global.spf : 1f);
		Character chara = this as Character;

		if (chara != null && grounded && groundedIce && useIce)
		{
			if (amount.x > 0f)
			{
				if (xIceVel < amount.x)
				{
					xIceVel += amount.x * Global.spf * 5f;
				}
			}
			else if (xIceVel > amount.x)
			{
				xIceVel += amount.x * Global.spf * 5f;
			}
			return;
		}
		Point moveAmount = amount.times(times);
		if (physicsCollider == null)
		{
			incPos(moveAmount);
			return;
		}
		freeFromCollision();
		Point incAmount = amount.clone().multiply(times);
		if (this is RideChaser)
		{
			incPos(incAmount);
			freeFromCollision();
			return;
		}
		Point? mtv = Global.level.getMtvDir(this, incAmount.x, incAmount.y, incAmount, pushIncline);
		if (mtv.HasValue && mtv.HasValue && mtv.GetValueOrDefault().magnitude > 10f)
		{
			mtv = Global.level.getMtvDir(this, incAmount.x, incAmount.y, null, pushIncline: false);
		}
		incPos(incAmount);
		if (mtv.HasValue)
		{
			incPos(mtv.Value.unitInc(0.01f));
		}
		freeFromCollision();
	}

	public void freeFromCollision()
	{
		foreach (CollideData collideData in Global.level.checkCollisionsActor(this, 0f, 0f))
		{
			if (this is Character && collideData.gameObject is Character)
			{
				(this as Character).insideCharacter = true;
				(collideData.gameObject as Character).insideCharacter = true;
				continue;
			}
			Point? freeVec = null;
			if (this is RideChaser)
			{
				freeVec = physicsCollider.shape.getMinTransVectorDir(collideData.otherCollider.shape, new Point(0f, -1f));
			}
			if (!freeVec.HasValue || freeVec.Value.magnitude > 20f)
			{
				freeVec = physicsCollider.shape.getMinTransVector(collideData.otherCollider.shape);
			}
			if (!freeVec.HasValue || (this is Character && freeVec.Value.magnitude > 20f))
			{
				break;
			}
			incPos(freeVec.Value.unitInc(0.01f));
		}
	}

	public Point? getGroundHit(float dist = 1000f)
	{
		return Global.level.raycast(pos, pos.addxy(0f, dist), new List<Type> { typeof(Wall) })?.hitData?.hitPoint;
	}

	public void setGlobalColliderTrigger(bool boolValue)
	{
		if (globalCollider != null)
		{
			globalCollider.isTrigger = boolValue;
		}
	}

	public void stopOnCeilingHit()
	{
		if (vel.y < 0f && Global.level.checkCollisionActor(this, 0f, -1f) != null)
		{
			vel.y = 0f;
		}
	}

	public virtual void releaseGrab(Actor grabber) {

	}

	public CollideData checkCollision(float incX, float incY)
	{
		return Global.level.checkCollisionActor(this, incX, incY, null, autoVel: true);
	}

	public void sendActorNetData()
	{
		byte[] networkIdBytes = Helpers.convertToBytes(netId.Value);
		if ((netId == 10 || netId == 11) && !(this is Flag))
		{
			return;
		}
		List<byte> args = new List<byte>
		{
			networkIdBytes[0],
			networkIdBytes[1]
		};
		int spriteIndex = Global.spriteNames.IndexOf(sprite.name);
		List<bool> mask = new List<bool>();
		for (int i = 0; i < 8; i++)
		{
			mask.Add(item: false);
		}
		mask[0] = !isStatic;
		mask[1] = !isStatic;
		mask[2] = syncScale;
		mask[3] = sprite.frames.Count > 1;
		mask[4] = angle.HasValue;
		mask[5] = visible;
		mask[6] = xDir != -1;
		mask[7] = yDir != -1;
		byte maskByte = Convert.ToByte(string.Join("", mask.Select((bool b) => b ? 1 : 0)), 2);
		args.Add(maskByte);
		if (mask[0])
		{
			byte[] xBytes5 = BitConverter.GetBytes(pos.x);
			args.AddRange(xBytes5);
		}
		if (mask[1])
		{
			byte[] yBytes6 = BitConverter.GetBytes(pos.y);
			args.AddRange(yBytes6);
		}
		if (mask[2])
		{
			args.Add((byte)(int)(xScale * 20f));
			args.Add((byte)(int)(yScale * 20f));
		}
		if (mask[3])
		{
			args.Add((byte)frameIndex);
		}
		if (mask[4])
		{
			byte[] angleBytes = BitConverter.GetBytes(angle.Value);
			args.AddRange(angleBytes);
		}
		byte[] spriteBytes = BitConverter.GetBytes((ushort)spriteIndex);
		args.AddRange(spriteBytes);
		if (this is Character character)
		{
			List<bool> charMask = new List<bool>();
			for (int j = 0; j < 8; j++)
			{
				charMask.Add(item: false);
			}
			charMask[0] = character.player.isX;
			charMask[1] = character.player.isVile;
			charMask[2] = character.player.isAxl;
			charMask[3] = character.acidTime > 0f;
			charMask[4] = character.burnTime > 0f;
			charMask[5] = character.chargeTime > 0f;
			charMask[6] = character.igFreezeProgress > 0f;
			charMask[7] = character.oilTime > 0f || character.infectedTime > 0f || character.vaccineTime > 0f;
			byte charMaskByte = Convert.ToByte(string.Join("", charMask.Select((bool b) => b ? 1 : 0)), 2);
			int weaponIndex = character.player.weapon.index;
			if (weaponIndex == 28)
			{
				weaponIndex = character.player.weapons[character.player.hyperChargeSlot].index;
			}
			int health = MathF.Ceiling(character.player.health);
			int maxHealth = MathF.Ceiling(character.player.maxHealth);
			if (character.player.currentMaverick != null)
			{
				health = MathF.Ceiling(character.player.currentMaverick.health);
				maxHealth = MathF.Ceiling(character.player.currentMaverick.maxHealth);
			}
			int ammo = ((character.player.weapon != null) ? ((int)character.player.weapon.ammo) : 0);
			int charIndex = character.player.charNum;
			int alliance = character.player.alliance;
			if (character.player.isZero)
			{
				ammo = (int)character.player.zeroGigaAttackWeapon.ammo;
			}
			if (character.player.isVile)
			{
				ammo = (int)character.player.vileAmmo;
			}
			if (character.player.isSigma)
			{
				ammo = (int)character.player.sigmaAmmo;
			}
			if (character.rideArmor != null)
			{
				ammo = MathF.Ceiling(character.rideArmor.health);
			}
			args.Add(charMaskByte);
			args.Add((byte)weaponIndex);
			args.Add((byte)health);
			args.Add((byte)maxHealth);
			args.Add((byte)ammo);
			args.Add((byte)charIndex);
			args.Add((byte)alliance);
			args.Add(character.updateAndGetNetCharState1());
			args.Add(character.updateAndGetNetCharState2());
			if (charMask[0])
			{
				byte[] armorBytes = BitConverter.GetBytes(character.player.armorFlag);
				args.AddRange(armorBytes);
			}
			if (charMask[1])
			{
				args.Add((byte)character.cannonAimNum);
			}
			if (charMask[2])
			{
				byte axlArmAngle = Helpers.angleToByte(character.netArmAngle);
				args.Add(axlArmAngle);
				byte[] netAxlArmSpriteIndexBytes = BitConverter.GetBytes((ushort)Global.spriteNames.IndexOf(character.getAxlArmSpriteName()));
				args.AddRange(netAxlArmSpriteIndexBytes);
				args.Add((byte)character.player.axlBulletType);
			}
			if (charMask[3])
			{
				args.Add((byte)(int)(character.acidTime * 20f));
			}
			if (charMask[4])
			{
				args.Add((byte)(int)(character.burnTime * 20f));
			}
			if (charMask[5])
			{
				args.Add((byte)(int)(character.chargeTime * 20f));
			}
			if (charMask[6])
			{
				args.Add((byte)(int)(character.igFreezeProgress * 20f));
			}
			if (charMask[7])
			{
				args.Add((byte)(int)(character.oilTime * 20f));
				args.Add((byte)(int)(character.infectedTime * 20f));
				args.Add((byte)(int)(character.vaccineTime * 20f));
			}
			byte[] raNetIdBytes = BitConverter.GetBytes((character.rideArmor?.netId).GetValueOrDefault());
			args.AddRange(raNetIdBytes);
			if (Global.level.supportsRideChasers)
			{
				byte[] rcNetIdBytes = BitConverter.GetBytes((character.rideChaser?.netId).GetValueOrDefault());
				args.AddRange(rcNetIdBytes);
			}
		}
		else if (this is Maverick maverick)
		{
			args.Add((byte)(int)(maverick.alpha * 100f));
			args.Add((byte)MathF.Ceiling(maverick.health));
			args.Add((byte)(int)(maverick.invulnTime * 20f));
			if (this is StingChameleon sc)
			{
				args.Add((byte)(sc.isInvisible ? 1u : 0u));
			}
			else if (this is WireSponge ws)
			{
				byte[] chargeTime = BitConverter.GetBytes(ws.chargeTime);
				args.AddRange(chargeTime);
			}
			else if (this is WheelGator wg)
			{
				args.Add((byte)(int)(wg.damageEaten));
			}
			else if (this is MorphMothCocoon mmc)
			{
				args.Add((byte)mmc.scrapAbsorbed);
				byte[] xBytes6 = BitConverter.GetBytes(mmc.latchPos.x);
				args.AddRange(xBytes6);
				byte[] yBytes5 = BitConverter.GetBytes(mmc.latchPos.y);
				args.AddRange(yBytes5);
			}
			else if (this is MagnaCentipede ms)
			{
				args.Add((byte)(ms.reversedGravity ? 1u : 0u));
			}
		}
		else if (this is RideArmor ra)
		{
			args.Add((byte)ra.raNum);
			args.Add((ra.character != null) ? ((byte)1) : ((byte)0));
			args.Add((byte)ra.neutralId);
			args.Add((byte)MathF.Ceiling(ra.health));
		}
		else if (this is RideChaser rc)
		{
			args.Add((byte)rc.drawState);
			args.Add((rc.character != null) ? ((byte)1) : ((byte)0));
			args.Add((byte)rc.neutralId);
			args.Add((byte)MathF.Ceiling(rc.health));
		}
		else if (this is Flag flag)
		{
			byte[] chrNetIdBytes = BitConverter.GetBytes((flag.bearer?.netId).GetValueOrDefault());
			args.AddRange(chrNetIdBytes);
			args.Add((byte)(flag.hasUpdraft() ? 1 : 0));
			args.Add((byte)(flag.pickedUpOnce ? 1 : 0));
			args.Add((byte)(int)flag.timeDropped);
		}
		else if (this is WSpongeSideChainProj sideChain)
		{
			byte[] xBytes4 = BitConverter.GetBytes(sideChain.netOrigin.x);
			args.AddRange(xBytes4);
			byte[] yBytes4 = BitConverter.GetBytes(sideChain.netOrigin.y);
			args.AddRange(yBytes4);
		}
		else if (this is WSpongeUpChainProj upChain)
		{
			byte[] xBytes3 = BitConverter.GetBytes(upChain.netOrigin.x);
			args.AddRange(xBytes3);
			byte[] yBytes3 = BitConverter.GetBytes(upChain.netOrigin.y);
			args.AddRange(yBytes3);
		}
		else if (this is BBuffaloBeamProj bbBeamProj)
		{
			byte[] xBytes2 = BitConverter.GetBytes(bbBeamProj.startPos.x);
			args.AddRange(xBytes2);
			byte[] yBytes2 = BitConverter.GetBytes(bbBeamProj.startPos.y);
			args.AddRange(yBytes2);
		}
		else if (this is MorphMBeamProj beamProj)
		{
			byte[] xBytes = BitConverter.GetBytes(beamProj.endPos.x);
			args.AddRange(xBytes);
			byte[] yBytes = BitConverter.GetBytes(beamProj.endPos.y);
			args.AddRange(yBytes);
		}
		else if (this is ViralSigmaBeamProj vsBeamProj)
		{
			byte[] botY = BitConverter.GetBytes(vsBeamProj.bottomY);
			args.AddRange(botY);
		}
		else if (this is KaiserSigmaBeamProj ksBeamProj)
		{
			byte[] beamAngle = BitConverter.GetBytes(ksBeamProj.beamAngle);
			byte[] beamWidth = BitConverter.GetBytes(ksBeamProj.beamWidth);
			args.AddRange(beamAngle);
			args.AddRange(beamWidth);
		}
		else if (this is GBeetleGravityWellProj wellProj)
		{
			args.Add((byte)wellProj.state);
			byte[] radiusFactor = BitConverter.GetBytes(wellProj.radiusFactor);
			args.AddRange(radiusFactor);
			byte[] maxRadius = BitConverter.GetBytes(wellProj.maxRadius);
			args.AddRange(maxRadius);
		}
		else if (this is VoltCSuckProj voltcSuckProj)
		{
			byte[] voltCatfishNetId = BitConverter.GetBytes((voltcSuckProj.vc?.netId).GetValueOrDefault());
			args.AddRange(voltCatfishNetId);
		}
		else if (this is BHornetCursorProj cursorProj)
		{
			byte[] targetNetId2 = BitConverter.GetBytes((cursorProj.target?.netId).GetValueOrDefault());
			args.AddRange(targetNetId2);
		}
		else if (this is BHornetBeeProj beeProj)
		{
			byte[] targetNetId = BitConverter.GetBytes((beeProj.latchTarget?.netId).GetValueOrDefault());
			args.AddRange(targetNetId);
		}
		else if (this is HexaInvoluteProj hiProj)
		{
			byte[] hiAng = BitConverter.GetBytes(hiProj.ang);
			args.AddRange(hiAng);
		}
		// Extra HyperDM flags.
		if (this is Character chara) {
			if (chara.player.isX) {
				args.Add(chara.overclockByte());
				args.Add(chara.overclockBlink);
			}
			else if (chara.player.isVile) {
				args.Add(chara.isLastStand ? (byte)1 : (byte)0);
				float sparkStacks = MathF.Round(chara.shiningSparkStacks * 4);
				if (sparkStacks > 250) { sparkStacks = 250; }
				args.Add((byte)sparkStacks);
				args.Add((byte)(chara.frozenCastleDrawStacks*10));
			}
			args.Add((byte)Math.Ceiling(chara.player.shieldHealth));
			args.Add((byte)chara.specialState);
		}
		if (this is Maverick mboss) {
			args.Add((byte)MathF.Ceiling(mboss.shieldHealth));
			args.Add(mboss.isInGrabState ? (byte)1 : (byte)0);
			args.Add(mboss.grounded ? (byte)1 : (byte)0);
		}
		if (this is RideArmor rarmor) {
			args.Add((byte)MathF.Ceiling(rarmor.goliathHealth));
			args.Add(rarmor.isPilotRide ? (byte)1 : (byte)0);
		}
		Global.serverClient?.rpc(RPC.updateActor, args.ToArray());
		lastPos = pos;
		lastSpriteIndex = spriteIndex;
		lastFrameIndex = frameIndex;
		lastXDir = xDir;
		lastYDir = yDir;
		lastAngle = angle;
	}

	public Player getOwner() {
		if (this is Character character) {
			return character.player;
		}
		if (this is Projectile projectile) {
			return projectile.damager.owner;
		}
		if (this is Maverick maverick) {
			return maverick.player;
		}
		if (this is Hunter hunter) {
			return hunter.player;
		}
		if (this is RideArmor rideArmor) {
			if (rideArmor.player != null) {
				return rideArmor.player;
			}
			if (!rideArmor.isNeutral) {
				return rideArmor.netOwner;
			}
		}
		if (this is RideChaser rideChaser) {
			if (rideChaser.player != null) {
				return rideChaser.player;
			}
		}
		if (this is Mechaniloid mechaniloid) {
			return mechaniloid.netOwner;
		}
		if (this is CrystalSnailShell crystalSnailShell) {
			return crystalSnailShell.netOwner;
		}
		return null;
	}
}
