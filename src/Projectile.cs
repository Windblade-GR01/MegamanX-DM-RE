using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class Projectile : Actor
{
	public struct WallPathNodeData
	{
		public WallPathNode bestStartNode;

		public Point? bestPointOnLine;

		public float minDist;
	}

	public Damager damager;

	public string fadeSprite;

	public Point fadeSpriteOffset;

	public string fadeSound;

	public float time;

	public float maxTime = float.MaxValue;

	public bool fadeOnAutoDestroy;

	public float moveDistance;

	public float maxDistance = float.MaxValue;

	public Weapon weapon;

	public bool destroyOnHit = true;

	public bool destroyOnHitWall;

	public bool reflectable;

	public bool reflectableByFlameBurner;

	public bool nonReflectableByFlameBurner;

	public bool forceDeflect;

	public bool flinchOnGuard = true;

	public int reflectCount;

	public bool shouldShieldBlock = true;

	public int projId;

	public float speed;

	public int healAmount;

	public bool isShield;

	public bool isReflectShield;

	public bool isDeflectShield;

	public bool shouldVortexSuck = true;

	private bool damagedOnce;

	public ShaderWrapper nightmareZeroShader;

	private const float leeway = 500f;

	private bool clangedOnce;

	private bool acidFadeOnce;

	public float shieldBounceTimeX;

	public float shieldBounceTimeY;

	public float shieldBounceMaxTime = 0.25f;

	public float wallCrawlSpeed = 250f;

	public bool wallCrawlUpdateAngle;

	private int wallCrawlDir = 1;

	private WallPathNode currentNode;

	private bool useLegacyWallCrawl;

	private GameObject currentWall;

	private List<Point> dests;

	private int? destIndex;

	private float initWallCooldown;

	public Player owner => damager.owner;

	public float halfShieldBounceMaxTime => shieldBounceMaxTime / 2f;
	
	public Actor hitboxActor = null;

	public bool releasePlasma = false;
	public bool hasReleasedPlasma = false; 

	public Projectile(Weapon weapon, Point pos, int xDir, float speed, float damage, Player player, string sprite, int flinch, float hitCooldown, ushort? netId, bool ownedByLocalPlayer)
		: base(sprite, pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.weapon = weapon;
		if (player?.character != null && player.isX &&
			player.character.hasOverclock(ArmorP.Arm) &&
			player.hasArmArmor(ArmorId.Xtreme)
		) {
			xtremeSpeedBuffNum = 1;
		}
		this.speed = speed;
		vel = new Point(speed * (float)xDir, 0f);
		useGravity = false;
		damager = new Damager(player, damage, flinch, hitCooldown);
		base.xDir = xDir;
		if (Global.level.gameMode.isTeamMode && !(this is NapalmPartProj) && !(this is FlameBurnerProj))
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
	}

	public void setIndestructableProperties()
	{
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
	}

	public float getSpeed()
	{
		return vel.magnitude;
	}

	public int getRpcAngle()
	{
		if (!base.angle.HasValue)
		{
			return 0;
		}
		return (int)(Helpers.to360(base.angle.Value) * 0.5f);
	}

	public override void update()
	{
		base.update();
		time += Global.spf;
		moveDistance += deltaPos.magnitude;
		if (time > maxTime || moveDistance > maxDistance || pos.x > (float)Global.level.width + 500f || pos.x < -500f || pos.y > (float)Global.level.height + 500f || pos.y < -500f)
		{
			if (fadeOnAutoDestroy)
			{
				destroySelf();
			}
			else
			{
				destroySelfNoEffect();
			}
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
	}

	public override List<ShaderWrapper> getShaders()
	{
		List<ShaderWrapper> shaders = new List<ShaderWrapper>();
		Player player = owner;
		if (player != null && player.character?.isNightmareZeroBS.getValue() == true && Global.shaders.ContainsKey("nightmareZero"))
		{
			if (nightmareZeroShader == null)
			{
				nightmareZeroShader = Helpers.cloneNightmareZeroPaletteShader("paletteNightmareZero");
			}
			shaders.Add(nightmareZeroShader);
		}
		if (shaders.Count > 0)
		{
			return shaders;
		}
		return base.getShaders();
	}

	public void reflect(Player player, bool playDingSound = true)
	{
		if (reflectCount > 0)
		{
			return;
		}
		reflectCount++;
		if (playDingSound)
		{
			playSound("ding");
		}
		if (this is RayGunProj)
		{
			(this as RayGunProj).reflectSide();
			damager.owner = player;
			return;
		}
		if (this is BoundBlasterProj)
		{
			(this as BoundBlasterProj).reflectSide();
			damager.owner = player;
			return;
		}
		damager.owner = player;
		xDir *= -1;
		time = 0f;
		if (this is ElectricSparkProj)
		{
			vel.y *= -1f;
		}
		if (this is RaySplasherProj)
		{
			float randY = Helpers.randomRange(-2f, 1f);
			vel.y *= randY;
		}
		if (this is StingProj)
		{
			vel.y *= -1f;
			yDir *= -1;
		}
		vel.x *= -1f;
	}

	public void deflect(Player player, bool playDingSound = true)
	{
		if (reflectCount <= 0)
		{
			reflectCount++;
			if (playDingSound)
			{
				playSound("ding");
			}
			damager.owner = player;
			time = 0f;
			if (damager.damage > 1f)
			{
				destroySelf();
			}
			float velAngle = vel.angle;
			if ((velAngle > 45f && velAngle < 135f) || (velAngle > 225f && velAngle < 315f))
			{
				base.angle = Helpers.to360(velAngle + (float)(Helpers.SignOr1(vel.x) * 135));
				vel = Point.createFromAngle(base.angle.Value).times(vel.magnitude);
				xDir = 1;
			}
			else
			{
				base.angle = Helpers.to360(velAngle - (float)(Helpers.SignOr1(vel.x) * 135));
				vel = Point.createFromAngle(base.angle.Value).times(vel.magnitude);
				xDir = 1;
			}
			if (this is RayGunProj)
			{
				(this as RayGunProj).onDeflect();
			}
			else if (this is BoundBlasterProj)
			{
				(this as BoundBlasterProj).onDeflect();
			}
		}
	}

	public void reflect2(Player player, float reflectAngle, bool sendRpc = false)
	{
		if (reflectCount > 0)
		{
			return;
		}
		reflectCount++;
		if (this is TorpedoProj torpedo)
		{
			torpedo.reflect(reflectAngle);
		}
		else if (this is GrenadeProj grenade)
		{
			if (grenade.deltaPos.isZero())
			{
				return;
			}
			grenade.vel = Point.createFromAngle(reflectAngle).times(grenade.speed);
		}
		else if (customAngleRendering)
		{
			customAngleRendering = false;
			xDir = 1;
			base.angle = reflectAngle;
			vel = Point.createFromAngle(reflectAngle).times(vel.magnitude);
		}
		else
		{
			base.angle = reflectAngle;
			vel = Point.createFromAngle(reflectAngle).times(vel.magnitude);
		}
		damager.owner = player;
		time = 0f;
		if (sendRpc)
		{
			RPC.reflectProj.sendRpc(netId, owner.id, reflectAngle);
		}
	}

	public bool getHeadshotVictim(Player player, out IDamagable victim, out Point? hitPoint)
	{
		victim = null;
		hitPoint = null;
		float w = base.collider?.shape.getRect().w() ?? 2f;
		foreach (Player enemy in Global.level.players)
		{
			Point? headPosNullable = enemy?.character?.getHeadPos();
			if (!headPosNullable.HasValue || !enemy.character.canBeDamaged(player.alliance, player.id, projId))
			{
				continue;
			}
			_ = headPosNullable.Value;
			Shape headShape = enemy.character.getHeadRect().getShape();
			Point dirToDest = vel.normalize();
			List<Point> positions = new List<Point>();
			positions.Add(pos);
			positions.Add(pos.add(dirToDest.leftNormal().times(w - 1f)));
			positions.Add(pos.add(dirToDest.rightNormal().times(w - 1f)));
			for (int i = 0; i < positions.Count; i++)
			{
				Point? intersectPoint = headShape.getIntersectPoint(positions[i], vel.times(Global.spf * 3f));
				if (intersectPoint.HasValue)
				{
					victim = enemy.character;
					hitPoint = intersectPoint.Value;
					return true;
				}
			}
		}
		return false;
	}

	public override void destroySelf(string spriteName = null, string fadeSound = null, bool disableRpc = false, bool doRpcEvenIfNotOwned = false, bool favorDefenderProjDestroy = false, Point? spriteOffset = null)
	{
		base.destroySelf(fadeSprite, this.fadeSound, disableRpc, doRpcEvenIfNotOwned, favorDefenderProjDestroy, fadeSpriteOffset);
	}

	public void destroySelfNoEffect(bool disableRpc = false, bool doRpcEvenIfNotOwned = false)
	{
		base.destroySelf(null, null, disableRpc, doRpcEvenIfNotOwned);
	}

	public static bool charsCanClang(Character attacker, Character defender)
	{
		if (attacker == null || defender == null)
		{
			return false;
		}
		if (attacker.player.alliance == defender.player.alliance)
		{
			return false;
		}
		if (!defender.sprite.name.Contains("attack") && !defender.sprite.name.Contains("block"))
		{
			return false;
		}
		if (defender.sprite.name.Contains("sigma2"))
		{
			return false;
		}
		if (attacker.isHyperZeroClangImmue())
		{
			return false;
		}
		if (attacker.pos.x >= defender.pos.x && (attacker.xDir != -1 || defender.xDir != 1))
		{
			return false;
		}
		if (attacker.pos.x < defender.pos.x && (attacker.xDir != 1 || defender.xDir != -1))
		{
			return false;
		}
		return true;
	}

	public bool canClangChar()
	{
		if (projId != (int)ProjIds.Sigma3ShieldBlock && (
			projId == (int)ProjIds.SwordBlock ||
			isShield || isDeflectShield ||
			isReflectShield
		)) {
			return true;
		}
		return false;
	}

	public bool canBeParried()
	{
		if (!(this is GenericMeleeProj))
		{
			return this is SigmaSlashProj;
		}
		return true;
	}

	public override void onCollision(CollideData other)
	{
		if (weapon == null)
		{
			return;
		}
		Projectile otherProj = other.gameObject as Projectile;
		if (ownedByLocalPlayer && damager != null && other?.gameObject is WheelGator) {
			WheelGator gator = other?.gameObject as WheelGator;
			if (gator != null
				&& gator.sprite.name == "wheelg_eat_start"
				&& gator.sprite.frameIndex >= 3 && gator.sprite.frameIndex <= 6
				&& reflectable
				&& damager.owner.alliance != gator.player.alliance
				&& Damager.hitFromFront(gator, this, owner, projId)
			) {
				playSound("hit", forcePlay: false, sendRpc: true);
				if (gator.netId != null && !gator.ownedByLocalPlayer && damager != null) {
					RPC.giveMaverickAmmo.sendRpc(damager.damage, gator.netId.Value);
				}
				if (gator.ownedByLocalPlayer && damager != null) {
					float ammoHeal = 1;
					if (damager.damage > 200) {
						ammoHeal = 200;
					} else if (damager.damage > 1) {
						ammoHeal = MathF.Ceiling(damager.damage);
					}
					gator.ammo += ammoHeal;
					if (gator.ammo > gator.maxAmmo) {
						gator.ammo = gator.maxAmmo;
					}
				}
				destroySelf(fadeSprite, fadeSound);
				return;
			}
		}
		if (ownedByLocalPlayer && other.gameObject is Character chara && chara.player.alliance != damager.owner.alliance) {
			if (chara.player.isRaidBoss &&
				chara.isInXtremeDash &&
				this is not RollingShieldProjCharged &&
				this is not GaeaShieldProj &&
				this is not GigaCrushProj &&
				this is not MegaCrushProj &&
				this is not TunnelFangProjCharged &&
				this is not RekkohaProj
			) {
				xtremeSpeedBuffNum = 2;
				reflect(chara.player, playDingSound: false);
				playSound("ding", forcePlay: false, sendRpc: true);
				return;
			}
			if (chara.player.isZero &&
				reflectable &&
				chara.sprite.name == "zero_block" &&
				Damager.hitFromFront(chara, this, owner, projId)
			) {
				if (!forceDeflect) {
					reflect(chara.player, playDingSound: false);
				} else {
					deflect(chara.player, playDingSound: false);
				}
				playSound("ding", forcePlay: false, sendRpc: true);
				return;
			}
		}

		if (otherProj != null && ((Damager.isSonicSlicer(projId) && otherProj.projId == 291) || (Damager.isSonicSlicer(otherProj.projId) && projId == 291)))
		{
			return;
		}
		if (this is GenericMeleeProj gmp && gmp.isZSaber())
		{
			Character character2 = owner.character;
			if (character2 == null || !character2.isCCImmune())
			{
				if (ownedByLocalPlayer && otherProj != null &&
					otherProj.owner.alliance != owner.alliance && (
							(otherProj.canClangChar() && charsCanClang(owner.character, otherProj.owner.character)) ||
							otherProj.isShield && otherProj.projId != (int)ProjIds.Sigma3ShieldBlock
						)
					)
				{
					if (!clangedOnce)
					{
						clangedOnce = true;
						owner.character.changeState(new ZeroClang(-owner.character.xDir), forceChange: true);
						owner.character.playSound("ding", forcePlay: false, sendRpc: true);
						if (other.hitData.hitPoint.HasValue)
						{
							new Anim(other.hitData.hitPoint.Value, "zsaber_shot_fade", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
						}
						destroySelf();
					}
					return;
				}
				if (other.gameObject is Character chr && charsCanClang(owner.character, chr))
				{
					return;
				}
			}
		}
		if (ownedByLocalPlayer)
		{
			if (shouldVortexSuck && otherProj is GenericMeleeProj otherGmp && otherProj.projId == 299 && damager.owner.alliance != otherProj.damager.owner.alliance && otherGmp.owningActor is WheelGator wheelGator)
			{
				destroySelfNoEffect();
				if (wheelGator.ownedByLocalPlayer)
				{
					wheelGator.feedWheelGator(damager.damage);
				}
				else
				{
					RPC.feedWheelGator.sendRpc(wheelGator, damager.damage);
				}
				return;
			}
			if (shouldVortexSuck && otherProj is GenericMeleeProj otherGmp2 && otherProj.projId == 384 && damager.owner.alliance != otherProj.damager.owner.alliance && otherGmp2.owningActor is DrDoppler drDoppler)
			{
				destroySelfNoEffect();
				if (drDoppler.ownedByLocalPlayer)
				{
					drDoppler.healDrDoppler(damager.owner, damager.damage);
				}
				else
				{
					RPC.healDoppler.sendRpc(drDoppler, damager.damage, damager.owner);
				}
				return;
			}
			if (this is ShotgunIceProj && this as ShotgunIceProj == other.gameObject)
			{
				return;
			}
			if (otherProj != null && otherProj.isReflectShield && reflectable && damager.owner.alliance != otherProj.damager.owner.alliance && deltaPos.x != 0f && Math.Sign(deltaPos.x) != otherProj.xDir)
			{
				if (!forceDeflect) {
					reflect(otherProj.owner, playDingSound: false);
				} else {
					deflect(otherProj.owner, playDingSound: false);
				}
				playSound("ding", forcePlay: false, sendRpc: true);
			}
			if (otherProj != null && otherProj.isDeflectShield && reflectable && damager.owner.alliance != otherProj.damager.owner.alliance && deltaPos.x != 0f && Math.Sign(deltaPos.x) != otherProj.xDir)
			{
				deflect(otherProj.owner, playDingSound: false);
				playSound("SigmaSaberBlock", forcePlay: false, sendRpc: true);
			}
			if (otherProj != null && otherProj.isShield && damager.owner.alliance != otherProj.damager.owner.alliance && ((!(this is ParasiticBombProj) && !(this is ParasiticBombProjCharged)) || (otherProj.projId != 68 && otherProj.projId != 69 && otherProj.projId != 70)))
			{
				bool isDestroyable = otherProj is IDamagable;
				if (shouldShieldBlock && !isDestroyable)
				{
					destroySelf(fadeSprite, fadeSound);
					playSound("ding", forcePlay: false, sendRpc: true);
					return;
				}
			}
			if (other.gameObject is BubbleSplashProjCharged otherBsc &&
				damager.owner.alliance != otherProj.damager.owner.alliance
			) {
				otherBsc.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
				if (shouldShieldBlock && !(this is SpinWheelProj) &&
					!(this is SpinWheelProjCharged) && !(this is SpinWheelProjCharged)
				) {
					destroySelf(fadeSprite, fadeSound);
					return;
				}
			}
			if (otherProj != null && otherProj is FrostShieldProj && projId == 133)
			{
				otherProj.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			ShotgunIceProjSled otherPenguinSled = other.gameObject as ShotgunIceProjSled;
			if ((this is FireWaveProj || this is FireWaveProjCharged) && otherPenguinSled != null && damager.owner.alliance != otherPenguinSled.damager.owner.alliance)
			{
				otherPenguinSled.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			FireWaveProjCharged otherFireWaveCharged = other.gameObject as FireWaveProjCharged;
			if ((this is TornadoProj || this is TornadoProjCharged) && otherFireWaveCharged != null && damager.owner.alliance != otherFireWaveCharged.damager.owner.alliance) {
				otherFireWaveCharged.putOutFire();
			}
			FireWaveProjChargedStart otherFireWaveChargedStart = other.gameObject as FireWaveProjChargedStart;
			if ((this is TornadoProj || this is TornadoProjCharged) && otherFireWaveChargedStart != null && damager.owner.alliance != otherFireWaveChargedStart.damager.owner.alliance) {
				otherFireWaveChargedStart.putOutFire();
			}
			FlameMBigFireProj otherFlameMBigFire = other.gameObject as FlameMBigFireProj;
			if ((this is TornadoProj || this is TornadoProjCharged) && otherFlameMBigFire != null && damager.owner.alliance != otherFlameMBigFire.damager.owner.alliance)
			{
				otherFlameMBigFire.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			SpeedBurnerProj otherSpeedBurner = other.gameObject as SpeedBurnerProj;
			if ((this is BubbleSplashProj || this is BubbleSplashProjCharged) && otherSpeedBurner != null && damager.owner.alliance != otherSpeedBurner.damager.owner.alliance)
			{
				otherSpeedBurner.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
		}
		Character character = other.gameObject as Character;
		IDamagable damagable = other.gameObject as IDamagable;
		Actor damagableActor = damagable as Actor;
		if (damagable != null && !damagedOnce && other.otherCollider.isHurtBox())
		{
			if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId))
			{
				Point? hitPos = other.otherCollider.shape.getIntersectPoint(pos, vel);
				if (hitPos.HasValue && destroyOnHit)
				{
					changePos(hitPos.Value);
				}
				bool weakness = false;
				if (character != null && character.player.isX) {
					int wi = character.player.weapon.weaknessIndex;
					if (wi > 0 && wi == weapon.index)
					{
						weakness = true;
					}
				}
				if (this is BlackArrowProj && destroyed)
				{
					return;
				}
				if ((this is BlackArrowProj || this is SpiralMagnumProj) && character != null && character.isAlwaysHeadshot())
				{
					weakness = true;
				}
				if (owner.ownedByLocalPlayer &&
					character != null && (
						projId == (int)ProjIds.CopyShot ||
						projId == (int)NewProjIds.CurseBullet
					)
				) {
					owner.copyShotDamageEvents.Add(new CopyShotDamageEvent(character));
				}
				bool didDealDamage = false;
				if (shouldDealDamage(damagable)) {
					if (!isDefenderFavored()) {
						if (ownedByLocalPlayer) {
							didDealDamage = damager.applyDamage(damagable, weakness, weapon, this, projId);
						}
					} else if (damagable.actor().ownedByLocalPlayer) {
						didDealDamage = damager.applyDamage(damagable, weakness, weapon, this, projId);
					}
				}
				onDamageHit(damagable, didDealDamage);
				onHitDamagable(damagable);
			}
			bool isMaverickHealProj = projId == 319 || projId == 315;
			if (ownedByLocalPlayer && (damagable != damager.owner.character)
				&& (!isMaverickHealProj || damagable is not Maverick mvrk || damager.owner != mvrk.player)
				&& damagable.canBeHealed(damager.owner.alliance)
				&& healAmount > 0
			) {
				if (Global.serverClient == null || damagableActor.ownedByLocalPlayer)
				{
					damagable.heal(owner, healAmount, allowStacking: false, drawHealText: true);
				}
				else
				{
					RPC.heal.sendRpc(owner, damagableActor.netId.Value, healAmount);
				}
				onHealingHit(damagable);
				onHitDamagable(damagable);
			}
			if (projId == 381 && ownedByLocalPlayer && damagable is Character damagableChr && damagableChr.player.alliance == damager.owner.alliance)
			{
				playSound("drDopplerVaccine", forcePlay: false, sendRpc: true);
				damagableChr.addVaccineTime(2f);
				RPC.actorToggle.sendRpc(damagableChr.netId, RPCActorToggleType.AddVaccineTime);
				destroySelf();
			}
		}
		if (other.gameObject is Wall)
		{
			onHitWall(other);
		}
	}

	public virtual bool shouldDealDamage(IDamagable damagable)
	{
		return true;
	}

	public virtual void onHitDamagable(IDamagable damagable) {
		if (ownedByLocalPlayer && releasePlasma && !hasReleasedPlasma) {
			float xThreshold = 10;
			Point targetPos = damagable.actor().getCenterPos();
			float distToTarget = MathF.Abs(targetPos.x - pos.x);
	
			int spawnXDir = xDir;
			if (deltaPos.x != 0) {
				spawnXDir = Math.Sign(deltaPos.x);
			} else if (distToTarget != 0) {
				spawnXDir = Math.Sign(targetPos.x - pos.x);
			} else if (MathF.Abs(xDir) != 0) {
				spawnXDir = Math.Sign(xDir);
			} else {
				spawnXDir = Helpers.randomRange(0, 1) != 0 ? 1 : -1;
			}
			Point spawnPoint = pos;
			if (distToTarget > xThreshold) {
				spawnPoint = new Point(targetPos.x + xThreshold * Math.Sign(pos.x - targetPos.x), pos.y);
			}
			new BusterForcePlasmaHit(0, weapon, spawnPoint, spawnXDir, owner, owner.getNextActorNetId(), rpc: true);
			hasReleasedPlasma = true;
		}
		if (destroyOnHit) {
			damagedOnce = true;
			destroySelf(fadeSprite, fadeSound, disableRpc: false, doRpcEvenIfNotOwned: false, isDefenderFavoredAndOwner());
		}
	}

	public virtual void onDamageHit(IDamagable damagable, bool didDamage) {
		return;
	}

	public virtual void onHealingHit(IDamagable damagable) {
		return;
	}


	public virtual DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		return null;
	}

	public void updateDamager(float? damage = null, int? flinch = null)
	{
		if (damager != null)
		{
			damager.damage = damage ?? damager.damage;
			damager.flinch = flinch ?? damager.flinch;
			if (ownedByLocalPlayer && netId.HasValue)
			{
				RPC.changeDamage.sendRpc(netId.Value, damager.damage, damager.flinch);
			}
		}
	}

	public virtual void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer && destroyOnHitWall)
		{
			destroySelf();
		}
	}

	private void rpcCreateHelper(Point pos, Player player, ushort netProjId, int xDirOrAngle, bool isAngle, float damage, int flinch, params byte[] extraData)
	{
		byte[] projIdBytes = BitConverter.GetBytes((ushort)projId);
		byte[] xBytes = BitConverter.GetBytes(pos.x);
		byte[] yBytes = BitConverter.GetBytes(pos.y);
		byte[] netProjIdByte = BitConverter.GetBytes(netProjId);
		byte[] damageBytes = BitConverter.GetBytes(damage);
		byte flinchByte = (byte)flinch;
		List<byte> bytes = new List<byte>
		{
			projIdBytes[0],
			projIdBytes[1],
			xBytes[0],
			xBytes[1],
			xBytes[2],
			xBytes[3],
			yBytes[0],
			yBytes[1],
			yBytes[2],
			yBytes[3],
			(byte)player.id,
			netProjIdByte[0],
			netProjIdByte[1],
			isAngle ? ((byte)xDirOrAngle) : ((byte)(xDir + 128)),
			damageBytes[0],
			damageBytes[1],
			damageBytes[2],
			damageBytes[3],
			flinchByte
		};
		if (extraData != null && extraData.Length != 0)
		{
			bytes.AddRange(extraData);
		}
		Global.serverClient?.rpc(RPC.createProj, bytes.ToArray());
	}

	public virtual void rpcCreate(Point pos, Player player, ushort netProjId, int xDir, params byte[] extraData)
	{
		rpcCreateHelper(pos, player, netProjId, xDir, isAngle: false, damager.damage, damager.flinch, extraData);
	}

	public virtual void rpcCreateAngle(Point pos, Player player, ushort netProjId, int angle, params byte[] extraData)
	{
		rpcCreateHelper(pos, player, netProjId, angle, isAngle: true, damager.damage, damager.flinch, extraData);
	}

	public void acidFadeEffect()
	{
		if (!acidFadeOnce)
		{
			acidFadeOnce = true;
			new Anim(pos.addxy(0f, -3f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -50f);
			new Anim(pos.addxy(-3f, 0f), "acidburst_fade", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer);
			new Anim(pos.addxy(0f, -6f), "acidburst_fade", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer);
			new Anim(pos.addxy(3f, -3f), "acidburst_fade", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer);
		}
	}

	public void acidSplashEffect(CollideData other, ProjIds projId)
	{
		Point hitPoint = other.hitData.hitPoint ?? pos;
		int yDir = 1;
		int downY = 1;
		Point norm = other.hitData.normal ?? new Point(0f, -1f);
		bool isSide = norm.isSideways();
		if (!isSide && norm.y > 0f)
		{
			yDir = -1;
			downY = 0;
		}
		acidSplashParticles(hitPoint, isSide, yDir, downY, projId);
		new Anim(hitPoint, isSide ? "acidburst_splash_side" : "acidburst_splash", xDir, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).yDir = yDir;
		new Anim(hitPoint.addxy(-5f, 0f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -25f);
		new Anim(hitPoint.addxy(0f, -5f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -25f);
		new Anim(hitPoint.addxy(-2.5f, 5f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -25f);
	}

	public void acidSplashParticles(Point hitPoint, bool isSide, int yDir, int downY, ProjIds projId)
	{
		if (!isSide)
		{
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * 50, -150 * downY), projId, owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * 25, -150 * downY), projId, owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * -25, -150 * downY), projId, owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * -50, -150 * downY), projId, owner, owner.getNextActorNetId(), rpc: true);
		}
		else
		{
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 10, -150f), projId, owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 20, -75f), projId, owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 30, -35f), projId, owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 40, 0f), projId, owner, owner.getNextActorNetId(), rpc: true);
		}
	}

	public void updateBubbleBounce()
	{
		if (shieldBounceTimeY > 0f)
		{
			shieldBounceTimeY += Global.spf;
			if (shieldBounceTimeY > shieldBounceMaxTime)
			{
				shieldBounceTimeY = 0f;
				xScale = 1f;
				yScale = 1f;
			}
			else
			{
				float progress2 = shieldBounceTimeY / halfShieldBounceMaxTime;
				if (progress2 > 1f)
				{
					progress2 = 2f - progress2;
				}
				yScale = 1f - progress2 * 0.5f;
				xScale = 1f + progress2 * 0.5f;
			}
		}
		if (!(shieldBounceTimeX > 0f))
		{
			return;
		}
		shieldBounceTimeX += Global.spf;
		if (shieldBounceTimeX > shieldBounceMaxTime)
		{
			shieldBounceTimeX = 0f;
			xScale = 1f;
			yScale = 1f;
			return;
		}
		float progress = shieldBounceTimeX / halfShieldBounceMaxTime;
		if (progress > 1f)
		{
			progress = 2f - progress;
		}
		xScale = 1f - progress * 0.5f;
		yScale = 1f + progress * 0.5f;
	}

	public void startShieldBounceX()
	{
		if (shieldBounceTimeX == 0f)
		{
			shieldBounceTimeX = Global.spf;
		}
	}

	public void startShieldBounceY()
	{
		if (shieldBounceTimeY == 0f)
		{
			shieldBounceTimeY = Global.spf;
		}
	}

	public void setupWallCrawl(Point initialMoveDir)
	{
		useLegacyWallCrawl = Global.level.levelData.wallPathNodes.Count == 0;
		if (ownedByLocalPlayer)
		{
			if (useLegacyWallCrawl)
			{
				setupLegacyWallCrawl();
			}
			else
			{
				setupModernWallCrawl(initialMoveDir);
			}
		}
	}

	public void updateWallCrawl()
	{
		if (useLegacyWallCrawl)
		{
			updateLegacyWallCrawl();
		}
		else
		{
			updateModernWallCrawl();
		}
	}

	public WallPathNodeData getBestWallPath(List<WallPathNode> wallPaths)
	{
		WallPathNode bestStartNode = null;
		Point? bestPointOnLine = null;
		float minDist = float.MaxValue;
		foreach (WallPathNode node in wallPaths)
		{
			if (!node.isPointTooFar(pos, 30))
			{
				Point closestPointOnLine = node.line.closestPointOnLine(pos);
				float distToLine = pos.distanceTo(closestPointOnLine);
				if (distToLine < minDist)
				{
					minDist = distToLine;
					bestStartNode = node;
					bestPointOnLine = closestPointOnLine;
				}
			}
		}
		WallPathNodeData result = default(WallPathNodeData);
		result.bestStartNode = bestStartNode;
		result.bestPointOnLine = bestPointOnLine;
		result.minDist = minDist;
		return result;
	}

	public void setupModernWallCrawl(Point initialMoveDir)
	{
		WallPathNodeData bestWallPath1 = getBestWallPath(Global.level.levelData.wallPathNodes);
		WallPathNodeData bestWallPath2 = getBestWallPath(Global.level.levelData.wallPathNodesInverted);
		if (bestWallPath1.bestStartNode == null || bestWallPath2.bestStartNode == null)
		{
			useLegacyWallCrawl = true;
			setupLegacyWallCrawl();
			return;
		}
		float initialMoveAngle = initialMoveDir.angle;
		float crawlAngle1 = bestWallPath1.bestStartNode.angle;
		float crawlAngle2 = bestWallPath2.bestStartNode.angle;
		WallPathNodeData bestWallPathToUse;
		if (Helpers.getClosestAngleDiff(initialMoveAngle, crawlAngle1) < Helpers.getClosestAngleDiff(initialMoveAngle, crawlAngle2))
		{
			bestWallPathToUse = bestWallPath1;
			wallCrawlDir = 1;
		}
		else
		{
			bestWallPathToUse = bestWallPath2;
			wallCrawlDir = -1;
		}
		if (bestWallPathToUse.minDist > 30f)
		{
			useLegacyWallCrawl = true;
			setupLegacyWallCrawl();
		}
		else
		{
			currentNode = bestWallPathToUse.bestStartNode;
			changePos(bestWallPathToUse.bestPointOnLine.Value);
		}
	}

	public void updateModernWallCrawl()
	{
		WallPathNode nextNode = currentNode.next;
		Point destPoint = nextNode.point;
		Point dirToDest = pos.directionToNorm(destPoint);
		move(dirToDest.times(wallCrawlSpeed));
		if (wallCrawlUpdateAngle)
		{
			base.angle = dirToDest.angle;
		}
		if (pos.distanceTo(destPoint) < 5f)
		{
			currentNode = nextNode;
		}
	}

	public void setupLegacyWallCrawl()
	{
		List<CollideData> wallCollideDatas = Global.level.getTriggerList(this, 0f, 0f, null, typeof(Wall));
		if (wallCollideDatas.Count == 0)
		{
			initWall(null, null, useCooldown: false);
			return;
		}
		Tuple<Line, CollideData> bestWallCollideData = getAllowedWallCollideDatas(wallCollideDatas).OrderBy(delegate(Tuple<Line, CollideData> cd)
		{
			Line item = cd.Item1;
			return MathF.Abs(item.y2 - item.y1) / Helpers.clampMin(MathF.Abs(item.x2 - item.x1), 1f);
		}).FirstOrDefault();
		if (bestWallCollideData != null)
		{
			initWall(bestWallCollideData.Item2, bestWallCollideData.Item1, useCooldown: false);
		}
		else
		{
			initWall(null, null, useCooldown: false);
		}
	}

	public void updateLegacyWallCrawl()
	{
		Helpers.decrementTime(ref initWallCooldown);
		if (!destIndex.HasValue)
		{
			return;
		}
		Point destPoint = dests[destIndex.Value];
		Point dirToDest = pos.directionToNorm(destPoint);
		move(dirToDest.times(wallCrawlSpeed));
		if (pos.distanceTo(destPoint) < 5f)
		{
			destIndex += wallCrawlDir;
			if (destIndex >= dests.Count)
			{
				destIndex = 0;
			}
			else if (destIndex < 0)
			{
				destIndex = dests.Count - 1;
			}
		}
		Point origin = pos;
		List<CollideData> collideDatas = Global.level.raycastAll(origin, origin.add(dirToDest.times(12f)), new List<Type> { typeof(Wall) });
		Point origin2 = origin.add(dirToDest.leftNormal().times(12f));
		collideDatas.AddRange(Global.level.raycastAll(origin2, origin2.add(dirToDest.times(12f)), new List<Type> { typeof(Wall) }));
		Point origin3 = origin.add(dirToDest.rightNormal().times(12f));
		collideDatas.AddRange(Global.level.raycastAll(origin3, origin3.add(dirToDest.times(12f)), new List<Type> { typeof(Wall) }));
		if (!collideDatas.Any((CollideData cd) => currentWall.name != cd.gameObject.name))
		{
			return;
		}
		Global.breakpoint = true;
		collideDatas = Global.level.checkCollisionsShape(base.collider.shape, null).FindAll((CollideData cd) => cd.gameObject is Wall);
		Tuple<Line, CollideData> bestWallCollideData = getAllowedWallCollideDatas(collideDatas).FirstOrDefault((Tuple<Line, CollideData> cd) => cd.Item2.gameObject.name != currentWall.name);
		Global.breakpoint = false;
		if (bestWallCollideData != null)
		{
			CollideData collideData = bestWallCollideData.Item2;
			Line line = bestWallCollideData.Item1;
			if (!(collideData?.hitData?.normal ?? new Point(0f, 0f)).isZero())
			{
				initWall(collideData, line, useCooldown: true);
			}
		}
	}

	private List<Tuple<Line, CollideData>> getAllowedWallCollideDatas(List<CollideData> wallCollideDatas)
	{
		List<Tuple<Line, CollideData>> results = new List<Tuple<Line, CollideData>>();
		_ = Global.breakpoint;
		foreach (CollideData wallCollideData in wallCollideDatas)
		{
			foreach (Line line in wallCollideData.hitData.distinctHitLines)
			{
				results.Add(new Tuple<Line, CollideData>(line, wallCollideData));
			}
		}
		foreach (Tuple<Line, CollideData> item in results)
		{
			_ = item;
		}
		return results;
	}

	public void initWall(CollideData wallCollideData, Line? line, bool useCooldown)
	{
		if (useCooldown)
		{
			if (initWallCooldown > 0f)
			{
				return;
			}
			initWallCooldown = 0.1f;
		}
		destIndex = null;
		if (wallCollideData != null && line.HasValue)
		{
			currentWall = wallCollideData.gameObject;
			dests = currentWall.collider.shape.points;
			Point firstPoint = ((xDir == -1) ? line.Value.point1 : line.Value.point2);
			for (int i = 0; i < dests.Count; i++)
			{
				if (dests[i].equals(firstPoint))
				{
					destIndex = i;
					break;
				}
			}
		}
		if (!destIndex.HasValue)
		{
			vel = new Point((float)xDir * wallCrawlSpeed, 0f);
		}
	}

	public bool isUpperPoint(Point point, List<Point> points)
	{
		int yLessThanCount = 0;
		foreach (Point p in points)
		{
			if (point.y < p.y)
			{
				yLessThanCount++;
			}
		}
		return yLessThanCount >= points.Count / 2;
	}

	public bool isLeftPoint(Point point, List<Point> points)
	{
		int xLessThanCount = 0;
		foreach (Point p in points)
		{
			if (point.x < p.x)
			{
				xLessThanCount++;
			}
		}
		return xLessThanCount >= points.Count / 2;
	}

	public void checkBigAcidUnderwater()
	{
		if (isUnderwater())
		{
			new BubbleAnim(pos, "bigbubble1").vel = new Point(0f, -75f);
			Global.level.delayedActions.Add(new DelayedAction(delegate
			{
				new BubbleAnim(pos, "bigbubble2").vel = new Point(0f, -75f);
			}, 0.1f));
			new BubbleAnim(pos.addxy(5f, -5f), "bigbubble1").vel = new Point(0f, -75f);
			Global.level.delayedActions.Add(new DelayedAction(delegate
			{
				new BubbleAnim(pos.addxy(5f, -5f), "bigbubble2").vel = new Point(0f, -75f);
			}, 0.1f));
			destroySelf();
		}
	}
}
