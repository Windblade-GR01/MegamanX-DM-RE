using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class Actor : GameObject
{
	public Sprite sprite;

	public bool useFrameProjs;

	public Dictionary<string, List<Projectile>> spriteFrameToProjs = new Dictionary<string, List<Projectile>>();

	public List<Projectile> globalProjs = new List<Projectile>();

	public int xDir;

	public int yDir;

	public bool xtremeSpeedBuff = false;

	public Point pos;

	public Point prevPos;

	public Point deltaPos;

	public Point vel;

	public float xPushVel;

	public float yPushVel;

	public float xFlinchPushVel;

	public float xIceVel;

	public float xSwingVel;

	public float landingVelY;

	public bool immuneToKnockback;

	public Dictionary<int, SoundWrapper> netSounds = new Dictionary<int, SoundWrapper>();

	public string startSound;

	public bool isStatic;

	public bool isMovementStopped;

	public bool startMethodCalled;

	public float? _angle;

	public bool customAngleRendering;

	public bool useGravity;

	public bool canBeGrounded = true;

	public bool grounded;

	public bool groundedIce;

	public bool ignoreIce;

	public Collider globalCollider;

	public HashSet<Collider> collidedInFrame;

	public Dictionary<RenderEffectType, RenderEffect> renderEffects = new Dictionary<RenderEffectType, RenderEffect>();

	public long zIndex;

	public bool visible = true;

	public bool timeSlow;

	public bool destroyed;

	public float alpha = 1f;

	public float xScale = 1f;

	public float yScale = 1f;

	public float gravityModifier = 1f;

	public bool reversedGravity;

	public float reversedGravityOffset = 40;

	public float gravityWellModifier = 1f;

	public MusicWrapper musicSource;

	public Dictionary<string, Collider> spriteToCollider = new Dictionary<string, Collider>();

	public bool checkLadderDown;

	public List<DamageText> damageTexts = new List<DamageText>();

	//public ShaderWrapper invisibleShader;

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
			if (!(this is Character))
			{
				return this is RideArmor;
			}
			return true;
		}
	}

	public string name { get; set; }

	public Dictionary<string, float> projectileCooldown { get; set; } = new Dictionary<string, float>();


	public Dictionary<int, float> flinchCooldown { get; set; } = new Dictionary<int, float>();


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

	public Frame currentFrame => sprite.getCurrentFrame();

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

	public Collider collider
	{
		get
		{
			if (globalCollider != null)
			{
				return globalCollider;
			}
			if (sprite?.hitboxes != null && sprite.hitboxes.Count > 0)
			{
				return sprite.hitboxes[0];
			}
			List<Collider> currentFrameHitboxes = sprite?.getCurrentFrame()?.hitboxes;
			if (currentFrameHitboxes != null && currentFrameHitboxes.Count > 0)
			{
				return currentFrameHitboxes[0];
			}
			return null;
		}
	}

	public Collider triggerCollider
	{
		get
		{
			if (useTriggerCollider())
			{
				if (globalCollider != null && globalCollider.isTrigger)
				{
					return globalCollider;
				}
				if (sprite?.hitboxes != null && sprite.hitboxes.Count > 0)
				{
					Collider hit2 = sprite.hitboxes.FirstOrDefault((Collider h) => h.isTrigger);
					if (hit2 != null)
					{
						return hit2;
					}
				}
				List<Collider> currentFrameHitboxes = sprite?.getCurrentFrame()?.hitboxes;
				if (currentFrameHitboxes != null && currentFrameHitboxes.Count > 0)
				{
					Collider hit = currentFrameHitboxes.FirstOrDefault((Collider h) => h.isTrigger);
					if (hit != null)
					{
						return hit;
					}
				}
			}
			return collider;
		}
	}

	public Point colliderCenterPos
	{
		get
		{
			if (collider == null)
			{
				return pos;
			}
			Rect? rect = collider.shape.getNullableRect();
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
	}

	public virtual List<ShaderWrapper> getShaders()
	{
		return null;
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
		collidedInFrame = new HashSet<Collider>();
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
			Global.serverClient?.rpc(RPC.createActor, bytes.ToArray());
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

	public virtual void changeSprite(string spriteName, bool resetFrame)
	{
		string oldSpriteName = sprite?.name;
		if (spriteName == null || (sprite != null && sprite.name == spriteName) || !Global.sprites.ContainsKey(spriteName))
		{
			return;
		}
		if (sprite != null && collider != null)
		{
			Global.level.removeFromGridFast(this);
		}
		int oldFrameIndex = sprite?.frameIndex ?? 0;
		float oldFrameTime = sprite?.frameTime ?? 0f;
		float oldAnimTime = sprite?.animTime ?? 0f;
		sprite = Global.sprites[spriteName].clone();
		_ = globalCollider;
		if (spriteToColliderMatch(spriteName, out var overrideGlobalCollider))
		{
			globalCollider = overrideGlobalCollider;
		}
		else
		{
			globalCollider = getGlobalCollider();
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
		if (collider != null)
		{
			Global.level.addGameObjectToGrid(this);
		}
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
			List<Collider> hitboxes = sprite.getCurrentFrame().hitboxes.FindAll((Collider h) => h.flag > 0);
			hitboxes.AddRange(sprite.hitboxes.FindAll((Collider h) => h.flag > 0));
			if (spriteFrameToProjs.ContainsKey(spriteKey) && spriteFrameToProjs[spriteKey] != null)
			{
				foreach (Projectile proj4 in spriteFrameToProjs[spriteKey])
				{
					proj4.incPos(deltaPos);
					updateProjFromHitbox(proj4);
				}
			}
			else if (hitboxes != null)
			{
				foreach (Collider hitbox in hitboxes)
				{
					Projectile proj3 = getProjFromHitboxBase(hitbox);
					if (proj3 != null)
					{
						if (!spriteFrameToProjs.ContainsKey(spriteKey) || spriteFrameToProjs[spriteKey] == null)
						{
							spriteFrameToProjs[spriteKey] = new List<Projectile>();
						}
						spriteFrameToProjs[spriteKey].Add(proj3);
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
		foreach (Projectile proj2 in globalProjs)
		{
			proj2.incPos(deltaPos);
			updateProjFromHitbox(proj2);
		}
		List<Projectile> projectiles = getGlobalProjs(globalProjs.Select((Projectile p) => p.projId).ToList());
		int i;
		for (i = globalProjs.Count - 1; i >= 0; i--)
		{
			if (!projectiles.Any((Projectile p) => p.projId == globalProjs[i].projId))
			{
				globalProjs[i].destroySelf();
				globalProjs.RemoveAt(i);
			}
		}
		foreach (Projectile proj in projectiles)
		{
			if (!globalProjs.Any((Projectile p) => p.projId == proj.projId))
			{
				Global.level.addGameObject(proj);
				globalProjs.Add(proj);
			}
		}
	}

	public virtual List<Projectile> getGlobalProjs(List<int> currentProjIds)
	{
		return new List<Projectile>();
	}

	public virtual Projectile getProjFromHitboxBase(Collider hitbox)
	{
		if (hitbox.flag == 0)
		{
			return null;
		}
		Point centerPoint = hitbox.shape.getRect().center();
		Projectile proj = getProjFromHitbox(hitbox, centerPoint);
		if (proj != null)
		{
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
		if (!ownedByLocalPlayer)
		{
			frameSpeed = 0f;
		}
		sprite?.update();
		bool wading = isWading();
		bool underwater = isUnderwater();
		float terminalVelUp = 1000f;
		float terminalVelDown = 1000f;
		if (underwater)
		{
			terminalVelDown = 200f;
		}
		Character chr = this as Character;
		RideArmor ra = this as RideArmor;
		float grav = Global.level.gravity * gravityModifier * gravityWellModifier;
		if (ownedByLocalPlayer)
		{
			if (useGravity && !grounded)
			{
				if (underwater)
				{
					grav *= 0.5f;
				}
				if (this is Character)
				{
					int bubbleCount = (this as Character).chargedBubbles.Count;
					float modifier = 1f;
					modifier = ((!underwater) ? (1f - 0.05f * (float)bubbleCount) : (1f - 0.01f * (float)bubbleCount));
					grav *= modifier;
				}
				vel.y += grav * Global.spf;
				if (vel.y > terminalVelDown)
				{
					vel.y = terminalVelDown;
				}
				else if (vel.y < 0f - terminalVelUp)
				{
					vel.y = 0f - terminalVelUp;
				}
			}
			if (Math.Abs(xPushVel) > 5f)
			{
				xPushVel = Helpers.lerp(xPushVel, 0f, Global.spf * 5f);
				CollideData wall3 = Global.level.checkCollisionActor(this, xPushVel * Global.spf, 0f);
				if (wall3 != null && wall3.gameObject is Wall)
				{
					xPushVel = 0f;
				}
			}
			else if (xPushVel != 0f)
			{
				xPushVel = 0f;
			}

			// Heavy Flinch Push
			if (Math.Abs(xFlinchPushVel) > 5) {
				xFlinchPushVel = Helpers.lerp(xFlinchPushVel, 0f, Global.spf * 5);
			} else if (xFlinchPushVel != 0f) {
				xFlinchPushVel = 0f;
			}

			if (Math.Abs(yPushVel) > 5) {
				yPushVel = Helpers.lerp(yPushVel, 0f, Global.spf * 5);
			} else if (yPushVel != 0f) {
				yPushVel = 0f;
			}

			if (Math.Abs(xSwingVel) > 0f)
			{
				if (chr != null)
				{
					if (chr.player.isX && (!chr.player.input.isHeld("dash", chr.player) || chr.flag != null))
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
				if (MathF.Abs(xIceVel) < 1f)
				{
					xIceVel = 0f;
				}
				else
				{
					CollideData wall = Global.level.checkCollisionActor(this, xIceVel * Global.spf, 0f);
					if (wall != null && wall.gameObject is Wall)
					{
						xIceVel = 0f;
					}
				}
			}
			float tempIceVel = xIceVel;
			if (!grounded) {
				tempIceVel = 0;
			}
			if (this is Character)
			{
				move(vel.addxy(tempIceVel + xFlinchPushVel + xPushVel + xSwingVel, yPushVel), useDeltaTime: true, pushIncline: false, useIce: false);
			}
			else if (this is RideArmor rideArmor) {
				float pushVal = xFlinchPushVel;
				if (rideArmor.raNum == 4) {
					pushVal *= 0.625f;
				}
				move(vel.addxy(tempIceVel + pushVal + xPushVel + xSwingVel, yPushVel), useDeltaTime: true, pushIncline: true, useIce: false);
			} else if (!isStatic)
			{
				if (xtremeSpeedBuff) {
					move(vel.addxy((vel.x*0.345f) + tempIceVel + xFlinchPushVel + xPushVel + xSwingVel, yPushVel), useDeltaTime: true, pushIncline: true, useIce: false);
				} else {
					move(vel.addxy(tempIceVel + xFlinchPushVel + xPushVel + xSwingVel, yPushVel), useDeltaTime: true, pushIncline: true, useIce: false);
				}
			}
			float yMod = ((!reversedGravity) ? 1 : (-1));
			if (chr?.charState is Grabbed)
			{
				grounded = false;
			}
			else if (collider != null && !collider.isTrigger && !isStatic && (canBeGrounded || useGravity))
			{
				float yDist = 1f;
				if (grounded)
				{
					yDist = 300f * Global.spf;
				}
				yDist *= yMod;
				CollideData collideData = Global.level.checkCollisionActor(this, 0f, yDist);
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
					groundedIce = false;
					if (hitWall != null && hitWall.slippery)
					{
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
		if (grounded && useGravity && Global.level.levelData.name == "factory_1v1")
		{
			move(new Point(-25f, 0f));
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
			gravityWellModifier = 1f;
		}
		if (!(this is CrackedWall))
		{
			foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, 0f, null))
			{
				registerCollision(trigger);
			}
		}

		for (int i = 0; i < damageHistory.Count - 1; i++) {
			if (Global.time - damageHistory[i].time > 15f && damageHistory.Count > 1) {
				damageHistory.RemoveAt(i);
				i--;
			}
		}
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
			if (character.isCStingInvisible() && character.cStingPaletteTime % 3f == 0f)
			{
				return false;
			}
			if (character.isInvulnBS.getValue() && Global.level.frameCount % 4 < 2)
			{
				return false;
			}
			if (character.isInvisibleBS.getValue() && !Global.shaderWrappers.ContainsKey("invisible") && character.player.alliance != Global.level.mainPlayer.alliance)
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

	public void getKillerAndAssister(ref Player killer, ref Player assister, ref int? weaponIndex, ref int? assisterProjId, ref int? assisterWeaponId)
	{
		if (damageHistory.Count > 0)
		{
			for (int j = damageHistory.Count - 1; j >= 0; j--)
			{
				if (!damageHistory[j].envKillOnly || !weaponIndex.HasValue)
				{
					DamageEvent lastAttacker = damageHistory[j];
					killer = lastAttacker.attacker;
					if (!weaponIndex.HasValue) {
						weaponIndex = lastAttacker.weapon;
					}
					break;
				}
			}
		}
		if (damageHistory.Count <= 1)
		{
			return;
		}
		for (int i = damageHistory.Count - 2; i >= 0; i--)
		{
			if (!damageHistory[i].envKillOnly || !weaponIndex.HasValue)
			{
				DamageEvent secondLastAttacker = damageHistory[i];
				if (secondLastAttacker.attacker != killer && !Damager.unassistable(secondLastAttacker.projId) && !(Global.time - secondLastAttacker.time > 2f))
				{
					assister = secondLastAttacker.attacker;
					assisterProjId = secondLastAttacker.projId;
					assisterWeaponId = secondLastAttacker.weapon;
				}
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

	public virtual Collider getGlobalCollider()
	{
		return null;
	}

	public virtual void postUpdate()
	{
	}

	public void moveToPosThenDestroy(Point destroyPos, float speed)
	{
		destroyPosSet = true;
		vel = pos.directionToNorm(destroyPos).times(speed);
		float distToDestroyPos = pos.distanceTo(destroyPos);
		maxDestroyTime = distToDestroyPos / speed;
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
			if (!Global.level.isSendMessageFrame())
			{
				return;
			}
			byte[] networkIdBytes = Helpers.convertToBytes(netId.Value);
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
			mask[2] = true;
			mask[3] = sprite.frames.Count > 1;
			mask[4] = angle.HasValue;
			mask[5] = visible;
			mask[6] = xDir != -1;
			mask[7] = yDir != -1;
			byte maskByte = Convert.ToByte(string.Join("", mask.Select((bool b) => b ? 1 : 0)), 2);
			args.Add(maskByte);
			if (mask[0])
			{
				byte[] xBytes = BitConverter.GetBytes(pos.x);
				args.AddRange(xBytes);
			}
			if (mask[1])
			{
				byte[] yBytes = BitConverter.GetBytes(pos.y);
				args.AddRange(yBytes);
			}
			if (mask[2])
			{
				byte[] spriteBytes = BitConverter.GetBytes((ushort)spriteIndex);
				args.AddRange(spriteBytes);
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
			if (this is Character character)
			{
				List<bool> charMask = new List<bool>();
				for (int j = 0; j < 8; j++)
				{
					charMask.Add(item: false);
				}
				charMask[0] = character.player.isX;
				charMask[1] = true;
				charMask[2] = character.player.isAxl;
				charMask[3] = character.acidTime > 0f;
				charMask[4] = character.burnTime > 0f;
				charMask[5] = character.chargeTime > 0f;
				charMask[6] = character.igFreezeProgress > 0f;
				charMask[7] = character.oilTime > 0f;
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
				if (character.player.isVile && character.rideArmor != null)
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
					byte[] raNetIdBytes = BitConverter.GetBytes((character.rideArmor?.netId).GetValueOrDefault());
					args.AddRange(raNetIdBytes);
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
					args.Add((byte)(int)(wg.damageEaten * 10f));
				}
				else if (this is MorphMothCocoon mmc)
				{
					args.Add((byte)mmc.scrapAbsorbed);
					byte[] xBytes5 = BitConverter.GetBytes(mmc.latchPos.x);
					args.AddRange(xBytes5);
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
			else if (this is Flag flag)
			{
				byte[] chrNetIdBytes = BitConverter.GetBytes((flag.chr?.netId).GetValueOrDefault());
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
			else if (this is BCrabShieldProj || this is BCrabSummonBubbleProj)
			{
				byte xScaleByte = (byte)(int)(xScale * 20f);
				byte yScaleByte = (byte)(int)(yScale * 20f);
				args.Add(xScaleByte);
				args.Add(yScaleByte);
			}
			else if (this is MorphMBeamProj beamProj)
			{
				byte[] xBytes2 = BitConverter.GetBytes(beamProj.endPos.x);
				args.AddRange(xBytes2);
				byte[] yBytes2 = BitConverter.GetBytes(beamProj.endPos.y);
				args.AddRange(yBytes2);
			}
			else if (this is ViralSigmaBeamProj vsBeamProj)
			{
				byte[] botY = BitConverter.GetBytes(vsBeamProj.bottomY);
				args.AddRange(botY);
			}

			// Extra HyperDM flags.
			if (this is Character chara) {
				if (chara.player.isX) {
					args.Add(chara.overclockByte());
					args.Add(chara.overclockBlink);
					args.Add(chara.isInXtremeDash ? (byte)1 : (byte)0);
				}
				else if (chara.player.isVile) {
					args.Add(chara.isLastStand ? (byte)1 : (byte)0);
				}
				args.Add((byte)Math.Ceiling(chara.player.shieldHealth));
			}
			if (this is Maverick mboss) {
				args.Add((byte)MathF.Ceiling(mboss.shieldHealth));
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
			return;
		}
		if (Global.time - lastNetUpdate > 5f && cleanUpOnNoResponse())
		{
			destroySelf(null, null, rpc: true);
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
		int spriteIndex2 = Global.spriteNames.IndexOf(sprite.name);
		if (netSpriteIndex.HasValue && netSpriteIndex != spriteIndex2)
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

	public void incPos(Point amount)
	{
		if (!isMovementStopped)
		{
			if (collider != null)
			{
				Global.level.removeFromGridFast(this);
			}
			pos.inc(amount);
			if (collider != null)
			{
				Global.level.addGameObjectToGrid(this);
			}
		}
	}

	public void changePos(Point newPos)
	{
		if (!isMovementStopped)
		{
			if (collider != null)
			{
				Global.level.removeFromGridFast(this);
			}
			pos = newPos;
			if (collider != null)
			{
				Global.level.addGameObjectToGrid(this);
			}
		}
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
		if (grounded && groundedIce && useIce && !ignoreIce &&
			(this is Character || this is RideArmor || this is Maverick || this is Hunter)
		)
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
		if (clampMode != 0)
		{
			_ = pos.add(amount.times(times)).x;
			_ = 0f;
		}
		if (collider == null)
		{
			pos.inc(amount.times(times));
			return;
		}
		freeFromCollision();
		Point incAmount = amount.clone().multiply(times);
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
		List<CollideData> allCollideDatas = Global.level.getAllCollideDatas(this, 0f, 0f);
		allCollideDatas.RemoveAll((CollideData cd) => cd.gameObject is WolfSigmaHandWall);
		foreach (CollideData collideData in allCollideDatas)
		{
			if (this is Character && collideData.gameObject is Character)
			{
				(this as Character).insideCharacter = true;
				(collideData.gameObject as Character).insideCharacter = true;
				continue;
			}
			Point? freeVec = collider.shape.getMinTransVector(collideData.collider.shape);
			if (!freeVec.HasValue || (this is Character && freeVec.Value.magnitude > 20f))
			{
				break;
			}
			incPos(freeVec.Value.unitInc(0.01f));
		}
	}

	public bool isRollingShield()
	{
		return this is RollingShieldProj;
	}

	public virtual void render(float x, float y)
	{
		float offsetX = (float)xDir * currentFrame.offset.x;
		float offsetY = (float)yDir * currentFrame.offset.y;
		Point alignOffset = sprite.getAlignOffset(frameIndex, xDir, yDir);
		float rx = pos.x + offsetX + alignOffset.x;
		float ry = pos.y + offsetY + alignOffset.y;
		Rect rect = new Rect(rx, ry, rx + currentFrame.rect.w(), ry + currentFrame.rect.h());
		Rect camRect = new Rect(Global.level.camX, Global.level.camY, Global.level.camX + (float)Global.viewScreenW, Global.level.camY + (float)Global.viewScreenH);
		if (!rect.overlaps(camRect))
		{
			return;
		}
		float drawX = pos.x + x + offsetX;
		float drawY = pos.y + y + offsetY;

		if (customAngleRendering)
		{
			renderFromAngle(x, y);
		}
		else
		{
			sprite.draw(frameIndex, drawX, drawY, xDir, yDir, getRenderEffectSet(), alpha, xScale, yScale, zIndex, getShaders(), angle.GetValueOrDefault(), this
			, armorShaders: getShadersArmor());
		}
		if (!Global.showHitboxes || collider == null)
		{
			return;
		}
		foreach (Collider allCollider in getAllColliders())
		{
			Color hitboxColor = new Color(173, 216, 230, 128);
			if (allCollider.flag == 1)
			{
				hitboxColor = new Color(byte.MaxValue, 0, 0, 128);
			}
			DrawWrappers.DrawPolygon(allCollider.shape.points, hitboxColor, fill: true, zIndex + 1);
		}
	}

	public void commonHealLogic(Player healer, float healAmount, float currentHealth, float maxHealth, bool drawHealText)
	{
		if (drawHealText && ownedByLocalPlayer)
		{
			float reportAmount = Helpers.clampMax(healAmount, maxHealth - currentHealth);
			if (reportAmount == 0f)
			{
				RPC.playSound.sendRpc("subtankFill", netId);
				return;
			}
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

	public void registerCollision(CollideData other)
	{
		if (!collidedInFrame.Contains(other.collider))
		{
			collidedInFrame.Add(other.collider);
			onCollision(other);
		}
	}

	public virtual void onCollision(CollideData other)
	{
	}

	public bool useTriggerCollider()
	{
		if (this is Character chr && chr.isHyperSigmaBS.getValue())
		{
			return true;
		}
		return false;
	}

	public List<Collider> getAllColliders()
	{
		List<Collider> colliders = new List<Collider>();
		if (globalCollider != null)
		{
			colliders.Add(globalCollider);
		}
		foreach (Collider collider2 in sprite.hitboxes)
		{
			colliders.Add(collider2);
		}
		foreach (Collider collider in currentFrame.hitboxes)
		{
			colliders.Add(collider);
		}
		return colliders;
	}

	public bool hasCollisionBox()
	{
		if (sprite.hitboxes.Count == 0)
		{
			return false;
		}
		if (sprite.hitboxes[0].isTrigger)
		{
			return false;
		}
		return true;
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

	public virtual void destroySelf(string spriteName = null, string fadeSound = null, bool rpc = false, bool doRpcEvenIfNotOwned = false, bool favorDefenderProjDestroy = false)
	{
		if (destroyed)
		{
			return;
		}
		destroyed = true;
		onDestroy();
		Global.level.removeGameObject(this);
		if (spriteName != null)
		{
			Anim anim = new Anim(getCenterPos(), spriteName, xDir, null, destroyOnEnd: true);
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
		if (!(this is Character) && (ownedByLocalPlayer || doRpcEvenIfNotOwned) && netId.HasValue && !rpc)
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
		return colliderCenterPos;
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

	public void updateProjectileCooldown()
	{
		foreach (string key2 in projectileCooldown.Keys.ToList())
		{
			string projName2 = key2;
			float cooldown2 = projectileCooldown[key2];
			if (cooldown2 > 0f)
			{
				projectileCooldown[projName2] = Helpers.clampMin(cooldown2 - Global.spf, 0f);
			}
		}
		foreach (int key in flinchCooldown.Keys.ToList())
		{
			int projName = key;
			float cooldown = flinchCooldown[key];
			if (cooldown > 0f)
			{
				flinchCooldown[projName] = Helpers.clampMin(cooldown - Global.spf, 0f);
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

	public Point getFirstPOIOrDefault(string tag)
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
}
