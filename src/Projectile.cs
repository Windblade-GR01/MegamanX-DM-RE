using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Projectile : Actor
{
	public Damager damager;

	public string fadeSprite;

	public string fadeSound;

	public float time;

	public float maxTime = float.MaxValue;

	public bool fadeOnAutoDestroy;

	public Weapon weapon;

	public bool destroyOnHit = true;

	public bool reflectable;

	public bool reflectable2;

	public int reflectCount;

	public bool shouldShieldBlock = true;

	public int projId;

	public float speed;

	public int healAmount;

	public bool iceShield;

	public bool shouldVortexSuck = true;

	private bool acidFadeOnce;

	public Player owner => damager.owner;

	public Projectile(Weapon weapon, Point pos, int xDir, float speed, float damage, Player player, string sprite, int flinch, float hitCooldown, ushort? netId, bool ownedByLocalPlayer)
		: base(sprite, pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.weapon = weapon;
		if (player?.character != null && player.isX
		&& player.character.hasOverclock(ArmorP.Arm) && player.hasArmArmor(ArmorID.Xtreme)) {
			speed *= 1.5f;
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
		int leeway = 500;
		if (time > maxTime || pos.x > (float)(Global.level.width + leeway) || pos.x < (float)(-leeway) || pos.y > (float)(Global.level.height + leeway) || pos.y < (float)(-leeway))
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

	public void sendChangeDamageRpc()
	{
		if (netId.HasValue)
		{
			RPC.changeDamage.sendRpc(netId.Value, damager.damage, damager.flinch);
		}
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
		else if (!pixelPerfectRotation)
		{
			pixelPerfectRotation = true;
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

	public override void destroySelf(string spriteName = null, string fadeSound = null, bool rpc = false, bool doRpcEvenIfNotOwned = false, bool favorDefenderProjDestroy = false)
	{
		base.destroySelf(fadeSprite, this.fadeSound, rpc, doRpcEvenIfNotOwned, favorDefenderProjDestroy);
	}

	public void destroySelfNoEffect(bool rpc = false, bool doRpcEvenIfNotOwned = false)
	{
		base.destroySelf(null, null, rpc, doRpcEvenIfNotOwned);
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
		if (attacker.isHyperZero())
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

	public bool canReflect()
	{
		if (this is GaeaShieldProj)
		{
			return true;
		}
		if (this is GenericMeleeProj gmp)
		{
			if (gmp.isZSaber())
			{
				return true;
			}
			if (gmp.projId == 93)
			{
				return true;
			}
		}
		return false;
	}

	public bool canClangChar()
	{
		if (this is GenericMeleeProj otherGmp && (otherGmp.projId == 93 || otherGmp.projId == 215 || otherGmp.isZSaber()))
		{
			return true;
		}
		return false;
	}

	public override void onCollision(CollideData other)
	{
		if (weapon == null)
		{
			return;
		}
		Projectile otherProj = other.gameObject as Projectile;
		if (this is GenericMeleeProj gmp && gmp.isZSaber())
		{
			Character character2 = owner.character;
			if (character2 == null || !character2.isCCImmuneHyperMode())
			{
				if (ownedByLocalPlayer && otherProj != null && otherProj.owner.alliance != owner.alliance && ((otherProj.canClangChar() && charsCanClang(owner.character, otherProj.owner.character)) || otherProj.iceShield))
				{
					owner.character.changeState(new ZeroClang(-owner.character.xDir), forceChange: true);
					owner.character.playSound("ding", forcePlay: false, sendRpc: true);
					if (other.hitData.hitPoint.HasValue)
					{
						new Anim(other.hitData.hitPoint.Value, "zsaber_shot_fade", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
					}
					destroySelf();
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
			if (this is ShotgunIceProj && this as ShotgunIceProj == other.gameObject)
			{
				return;
			}
			RollingShieldProj otherRs = other.gameObject as RollingShieldProj;
			RollingShieldProjCharged otherRsc = other.gameObject as RollingShieldProjCharged;
			if ((otherRs != null || otherRsc != null) && damager.owner.alliance != otherProj.damager.owner.alliance)
			{
				if (this is ElectricSparkProj || this is ElectricSparkProjCharged || this is PlasmaGunProj || projId == 228)
				{
					otherRs?.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
					otherRsc?.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
				}
				else
				{
					if (otherRsc != null)
					{
						float decAmount = damager.damage * 2f;
						otherRsc.decAmmo(decAmount);
						byte[] bytes = BitConverter.GetBytes(decAmount);
						Global.serverClient?.rpc(RPC.decShieldAmmo, (byte)otherProj.damager.owner.id, bytes[0], bytes[1], bytes[2], bytes[3]);
					}
					if (shouldShieldBlock)
					{
						destroySelf(fadeSprite, fadeSound);
						return;
					}
				}
			}
			if (otherProj != null && otherProj.canReflect() && reflectable && damager.owner.alliance != otherProj.damager.owner.alliance)
			{
				reflect(otherProj.owner, playDingSound: false);
				playSound("ding", forcePlay: false, sendRpc: true);
			}
			if (otherProj != null && otherProj.projId == 215 && reflectable && damager.owner.alliance != otherProj.damager.owner.alliance)
			{
				playSound("ding", forcePlay: false, sendRpc: true);
				destroySelf(fadeSprite, fadeSound);
				return;
			}
			if (other.gameObject is BubbleSplashProjCharged otherBsc && damager.owner.alliance != otherProj.damager.owner.alliance)
			{
				otherBsc.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
				if (shouldShieldBlock && !(this is SpinWheelProj) && !(this is SpinWheelProjCharged) && !(this is SpinWheelProjCharged))
				{
					destroySelf(fadeSprite, fadeSound);
					return;
				}
			}
			if (otherProj != null && otherProj.iceShield && damager.owner.alliance != otherProj.damager.owner.alliance && !(this is ParasiticBombProj) && !(this is ParasiticBombProjCharged))
			{
				bool isDestroyable = otherProj is IDamagable;
				if (shouldShieldBlock && !isDestroyable)
				{
					destroySelf(fadeSprite, fadeSound);
					playSound("ding");
					return;
				}
			}
			if (otherProj != null && otherProj is FrostShieldProj && projId == 120)
			{
				otherProj.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
			}
			ShotgunIceProjSled otherPenguinSled = other.gameObject as ShotgunIceProjSled;
			if ((this is FireWaveProj || this is FireWaveProjCharged) && otherPenguinSled != null && damager.owner.alliance != otherPenguinSled.damager.owner.alliance)
			{
				otherPenguinSled.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
			}
			FireWaveProjCharged otherFireWaveCharged = other.gameObject as FireWaveProjCharged;
			if ((this is TornadoProj || this is TornadoProjCharged) && otherFireWaveCharged != null && damager.owner.alliance != otherFireWaveCharged.damager.owner.alliance)
			{
				otherFireWaveCharged.putOutFire();
			}
			FireWaveProjChargedStart otherFireWaveChargedStart = other.gameObject as FireWaveProjChargedStart;
			if ((this is TornadoProj || this is TornadoProjCharged) && otherFireWaveChargedStart != null && damager.owner.alliance != otherFireWaveChargedStart.damager.owner.alliance)
			{
				otherFireWaveChargedStart.putOutFire();
			}
			FlameMBigFireProj otherFlameMBigFire = other.gameObject as FlameMBigFireProj;
			if ((this is TornadoProj || this is TornadoProjCharged) && otherFlameMBigFire != null && damager.owner.alliance != otherFlameMBigFire.damager.owner.alliance)
			{
				otherFlameMBigFire.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
			}
			SpeedBurnerProj otherSpeedBurner = other.gameObject as SpeedBurnerProj;
			if ((this is BubbleSplashProj || this is BubbleSplashProjCharged) && otherSpeedBurner != null && damager.owner.alliance != otherSpeedBurner.damager.owner.alliance)
			{
				otherSpeedBurner.destroySelf(null, null, rpc: false, doRpcEvenIfNotOwned: true);
			}
		}
		Character character = other.gameObject as Character;
		if (other.gameObject is IDamagable damagable)
		{
			if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId))
			{
				Point? hitPos = other.collider.shape.getIntersectPoint(pos, vel);
				if (hitPos.HasValue && destroyOnHit)
				{
					changePos(hitPos.Value);
				}
				bool weakness = false;
				if (character != null && character.player.isX)
				{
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
				if ((this is BlackArrowProj || this is SpiralMagnumProj) && character != null && character.sprite?.name?.Contains("_ra_") == true)
				{
					weakness = true;
				}
				if (owner.ownedByLocalPlayer && projId == 180 && character != null)
				{
					owner.copyShotDamageEvents.Add(new CopyShotDamageEvent(character));
				}
				if (shouldDealDamage(damagable))
				{
					if (!isDefenderFavored())
					{
						if (ownedByLocalPlayer)
						{
							damager.applyDamage(damagable, weakness, weapon, this, projId);
						}
					}
					else if (damagable.actor().ownedByLocalPlayer)
					{
						damager.applyDamage(damagable, weakness, weapon, this, projId);
					}
				}
				onHitDamagable(damagable);
			}
			if (ownedByLocalPlayer && damagable != damager.owner.character && damagable.canBeHealed(damager.owner.alliance) && healAmount > 0)
			{
				damagable.heal(healAmount, allowStacking: false);
				if (Global.serverClient != null)
				{
					Global.level.mainPlayer.healTeammateAmount = healAmount;
					RPC.heal.sendRpc((damagable as Actor).netId.Value, healAmount);
				}
				damager.owner.creditHealing(healAmount);
				onHitDamagable(damagable);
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

	public virtual void onHitDamagable(IDamagable damagable)
	{
		if (destroyOnHit)
		{
			destroySelf(fadeSprite, fadeSound, rpc: false, doRpcEvenIfNotOwned: false, isDefenderFavoredAndOwner());
		}
	}

	public virtual DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		return null;
	}

	public virtual void onHitWall(CollideData other)
	{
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

	public void acidSplashEffect(CollideData other)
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
		acidSplashParticles(hitPoint, isSide, yDir, downY);
		new Anim(hitPoint, isSide ? "acidburst_splash_side" : "acidburst_splash", xDir, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).yDir = yDir;
		new Anim(hitPoint.addxy(-5f, 0f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -25f);
		new Anim(hitPoint.addxy(0f, -5f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -25f);
		new Anim(hitPoint.addxy(-2.5f, 5f), "dust", 1, owner.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer).vel = new Point(0f, -25f);
	}

	public void acidSplashParticles(Point hitPoint, bool isSide, int yDir, int downY)
	{
		if (!isSide)
		{
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * 50, -150 * downY), owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * 25, -150 * downY), owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * -25, -150 * downY), owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(0f, -5 * yDir), 1, new Point(xDir * -50, -150 * downY), owner, owner.getNextActorNetId(), rpc: true);
		}
		else
		{
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 10, -150f), owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 20, -75f), owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 30, -35f), owner, owner.getNextActorNetId(), rpc: true);
			new AcidBurstProjSmall(weapon, hitPoint.addxy(-5 * xDir, 0f), 1, new Point(-xDir * 40, 0f), owner, owner.getNextActorNetId(), rpc: true);
		}
	}
}
