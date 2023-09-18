using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class Damager
{
	public Player owner;

	public float damage;

	public float hitCooldown;

	public int flinch;

	public float knockback;

	public bool noFlinchPush;

	public const float envKillDamage = 2000f;

	public const float switchKillDamage = 1000f;

	public const float ohkoDamage = 500f;

	public const float headshotModifier = 2f;

	public static readonly Dictionary<int, float> projectileFlinchCooldowns = new Dictionary<int, float>
	{
		{ (int)ProjIds.ElectricSpark, 1f },
		{ (int)ProjIds.TriadThunder, 1f },
		{ (int)ProjIds.TriadThunderBall, 1f },
		{ (int)ProjIds.TriadThunderBeam, 1f },
		{ (int)ProjIds.VoltTornado, 1f },
		{ (int)ProjIds.TornadoCharged, 1f },
		{ (int)ProjIds.AncientGun, 1f },
		//{ (int)ProjIds.KKnuckle2, 1f },
		//{ (int)ProjIds.KKnuckleSpinKick, 0.75f }, // Modified
		//{ (int)ProjIds.KKnuckleAirKick, 1f }, // Modified
		{ (int)ProjIds.MechPunch, 1f },
		{ (int)ProjIds.MechKangarooPunch, 1f },
		{ (int)ProjIds.MechGoliathPunch, 1f },
		{ (int)ProjIds.MechDevilBearPunch, 1f },
		{ (int)ProjIds.MechStomp, 1f },
		{ (int)ProjIds.MechChain, 1f },
		{ (int)ProjIds.TunnelFangCharged, 1f },
		{ (int)ProjIds.Headbutt, 1f },
		{ (int)ProjIds.RocketPunch, 1f },
		{ (int)ProjIds.InfinityGig, 1f },
		{ (int)ProjIds.SpoiledBrat, 1f },
		{ (int)ProjIds.SpinningBladeCharged, 1f },
		{ (int)ProjIds.Shingetsurin, 1f },
		{ (int)ProjIds.MagnetMineCharged, 1f },
		{ (int)ProjIds.MagnaCMagnetMine, 1f },
		{ (int)ProjIds.Sigma2ViralBeam, 1f },
		{ (int)ProjIds.Sigma2HopperDrill, 0.9f },
		{ (int)ProjIds.WSpongeChainSpin, 1f },
		{ (int)ProjIds.MorphMCSpin, 1f },
		{ (int)ProjIds.BCrabClaw, 1f },
		{ (int)ProjIds.SpeedBurnerCharged, 0.5f },
		{ (int)ProjIds.VelGMelee, 1f },
		{ (int)ProjIds.OverdriveOMelee, 1f },
		{ (int)ProjIds.WheelGSpinWheel, 2.5f },
		{ (int)ProjIds.Sigma3KaiserStomp, 1f },
		{ (int)ProjIds.Sigma3KaiserBeam, 1f },
		{ (int)ProjIds.UPPunch, 1f },
		{ (int)ProjIds.CopyShot, 1f },
		{ (int)ProjIds.NeonTClawAir, 1f },
		{ (int)ProjIds.NeonTClawDash, 1f },
		{ (int)ProjIds.VoltCTriadThunder, 1f },
		//{ (int)ProjIds.Rekkoha, 1f },
		//{ (int)ProjIds.HexaInvolute, 1f },
		{ (int)ProjIds.ZSaber2, 4f },
		{ (int)ProjIds.ZSaber3, 1.6f },
		// New HDM stuff.
		{ (int)ProjIds.FlameMOilFire, 2f },
		{ (int)ProjIds.PlasmaGun, 2f },
		{ (int)ProjIds.PlasmaGun2, 1.25f },
		{ (int)ProjIds.PlasmaGun2Hyper, 0.6f },
		{ (int)ProjIds.Sigma2Claw2, 1.75f },
		{ (int)ProjIds.BusterUnpo, 0.5f },
		{ (int)ProjIds.Sigma3KaiserMissile, 1f },
		{ (int)ProjIds.ZSabercrouch, 0.75f },
		{ (int)NewProjIds.RideStomp, 1f },
		{ (int)ProjIds.MechFrogGroundPound, 1f },
		{ (int)ProjIds.AcidBurstCharged, 1f },
		{ (int)ProjIds.TSeahorseAcid2, 1f },
		{ (int)ProjIds.WildHorseKick, 2f },
		{ (int)NewProjIds.VoltTornadoMK2, 1f },
		// Punchy Zero Stuff
		{ (int)ProjIds.KKnuckle2, 1 },
		{ (int)NewProjIds.ZBuster1k, 1 },
		{ (int)NewProjIds.ZBuster2k, 1 },
		{ (int)NewProjIds.ZBuster3k, 1 },
	};

	public Damager(Player owner, float damage, int flinch, float hitCooldown, float knockback = 0f)
	{
		this.owner = owner;
		this.damage = damage;
		this.flinch = flinch;
		this.hitCooldown = hitCooldown;
		this.knockback = knockback;
	}

	public bool applyDamage(IDamagable victim, bool weakness, Weapon weapon, Actor actor, int projId, float? overrideDamage = null, int? overrideFlinch = null, bool sendRpc = true)
	{
		if (weapon == null)
		{
			return false;
		}
		if (weapon is ItemTracer)
		{
			return false;
		}
		if (projId == (int)ProjIds.GravityWellCharged)
		{
			return false;
		}
		float newDamage = (overrideDamage.HasValue ? overrideDamage.Value : damage);
		int newFlinch = (overrideFlinch.HasValue ? overrideFlinch.Value : flinch);
		if (owner.character != null && owner.character.isBlackZero()
			&& projId != (int)ProjIds.Burn && projId != (int)ProjIds.ZBuster
		) {
			if (owner.character.isNightshadeZero()) {
				newDamage = MathF.Ceiling(newDamage * 1.25f);
			}
			if (newFlinch < 4) { newFlinch = 4; }
			else if (newFlinch < 12) { newFlinch = 12; }
			else if (newFlinch < 26) { newFlinch = 26; }
			else if (owner.character.isNightshadeZero()) { newFlinch = 36; }
		}
		if (victim is Character chr) {
			if (chr.player.isAxl && newFlinch > 0 && !chr.player.darknessTrigger) {
				bool allowFrail = true;
				if (actor is GenericMeleeProj gmp && gmp.owningActor is RideArmor || actor is RideStompProj) {
					allowFrail = false;
				}
				if (allowFrail) {
					if (newFlinch < 4) { newFlinch = 4; }
					else if (newFlinch < 12) { newFlinch = 10; }
					else if (newFlinch < 26) { newFlinch = 24; }
					else if (newFlinch < 36) { newFlinch = 34; }
					else { newFlinch = 40; }
				}
			}
			if (chr.isCCImmune()) {
				newFlinch = 0;
				weakness = false;
			}
		}
		return applyDamage(
			owner, newDamage, hitCooldown, newFlinch,
			victim as Actor, weakness, weapon.index, weapon.killFeedIndex,
			actor, projId, sendRpc, noFlinchPush
		);
	}

	public static bool applyDamage(
		Player owner, float damage, float hitCooldown, int flinch,
		Actor victim, bool weakness, int weaponIndex,
		int weaponKillFeedIndex, Actor damagingActor, int projId,
		bool sendRpc = true, bool noFlinchPush = false
	) {
		if (victim is Character chr && chr.isInvulnBS.getValue())
		{
			return false;
		}
		if (projId == 59 && victim.ownedByLocalPlayer && isVictimImmuneToQuake(victim))
		{
			return false;
		}
		Character character2 = owner.character;
		if (character2 != null && character2.isDarkHoldBS.getValue())
		{
			return false;
		}
		string[] key = new string[1];
		key[0] = projId + "_" + owner.id;
		if (projId == (int)ProjIds.Hyouretsuzan2) {
			key[0] = (int)ProjIds.Hyouretsuzan2 + "_" + owner.id;
		}
		if (projId == (int)ProjIds.GLauncher && damagingActor != null) {
			key[0] = (int)ProjIds.GLauncher + "_" + damagingActor.netId;
		}
		if (projId == (int)ProjIds.GLauncherSplash && damagingActor != null) {
			if (damagingActor is GrenadeExplosionProj gexplo) {
				key[0] = (int)ProjIds.GLauncher + "_" + gexplo.cooldownId;
			}
		}
		(int multiHitNum, float multiHiCooldown) = getMultiHitNum(projId);
		if (multiHitNum > 1) {
			key = new string[multiHitNum];
			for (int i = 0; i < multiHitNum; i++) {
				key[i] = (projId + i).ToString() + "_n" + i + "_" + owner.id;
			}
		}

		IDamagable damagable = victim as IDamagable;
		Character character = victim as Character;
		RideArmor rideArmor = victim as RideArmor;
		Maverick maverick = victim as Maverick;
		if (damagable == null) {
			return false;
		}
		float acidTime = 0;
		bool canHit = false;
		for (int i = 0; i < multiHitNum && !canHit; i++) {
			if (!damagable.projectileCooldown.ContainsKey(key[i])){
				damagable.projectileCooldown[key[i]] = 0f;
			}
			if (damagable.projectileCooldown[key[i]] <= 0) {
				damagable.projectileCooldown[key[i]] = hitCooldown;
				canHit = true;
				break;
			}
		}
		if (!canHit) {
			return false;
		} else {
			int[] extraCooldonws = getSharedCooldownFromId(projId);
			if (extraCooldonws != null) {
				foreach (int extraId in extraCooldonws) {
					damagable.projectileCooldown[extraId + "_" + owner.id] = hitCooldown;
				}
			}
		}
		if (hitCooldown > 0 && multiHitNum > 1) {
			for (int i = 0; i < multiHitNum; i++) {
				if (!damagable.projectileCooldown.ContainsKey(key[i])){
					damagable.projectileCooldown[key[i]] = 0f;
				}
				if (damagable.projectileCooldown[key[i]] <= 0) {
					damagable.projectileCooldown[key[i]] = multiHiCooldown;
				}
			}
		}
		if (sendRpc && victim.netId.HasValue)
		{
			ServerClient serverClient = Global.serverClient;
			if (serverClient != null && !serverClient.isLagging())
			{
				byte[] damageBytes = BitConverter.GetBytes(damage);
				byte[] hitCooldownBytes = BitConverter.GetBytes(hitCooldown);
				byte[] victimNetIdBytes = BitConverter.GetBytes(victim.netId.Value);
				byte[] actorNetIdBytes = BitConverter.GetBytes((damagingActor?.netId).GetValueOrDefault());
				byte[] projIdBytes = BitConverter.GetBytes(projId);
				byte byteFlinchPush = noFlinchPush ? (byte)1 : (byte)0;
				List<byte> byteParams = new List<byte>
				{
					(byte)owner.id,
					damageBytes[0],
					damageBytes[1],
					damageBytes[2],
					damageBytes[3],
					hitCooldownBytes[0],
					hitCooldownBytes[1],
					hitCooldownBytes[2],
					hitCooldownBytes[3],
					(byte)flinch,
					victimNetIdBytes[0],
					victimNetIdBytes[1],
					(byte)(weakness ? 1 : 0),
					(byte)weaponIndex,
					(byte)weaponKillFeedIndex,
					actorNetIdBytes[0],
					actorNetIdBytes[1],
					projIdBytes[0],
					projIdBytes[1],
					byteFlinchPush
				};
				RPC.applyDamage.sendRpc(byteParams.ToArray());
			}
		}
		if (owner.isDisguisedAxl && owner.character != null) {
			owner.character.disguiseCoverBlown = true;
			owner.disguiseRevealTime = 2;
		}
		if (damagable.isInvincible(owner, projId) && damage > 0f) {
			victim.playSound("ding");
			return true;
		}
		if (!damagable.canBeDamaged(owner.alliance, owner.id, projId))
		{
			return true;
		}
		if (damagable != null && !(damagable is CrackedWall) && owner != null && owner.isMainPlayer && !isDot(projId)) {
			owner.delaySubtank();
		}
		if (damagable is CrackedWall cw)
		{
			float? overrideDamage = CrackedWall.canDamageCrackedWall(projId, cw);
			if (overrideDamage.HasValue && overrideDamage == 0f && damage > 0f)
			{
				cw.playSound("ding");
				return true;
			}
			damage = overrideDamage ?? damage;
		}
		if (damagable != null && owner != null)
		{
			DamagerMessage damagerMessage = null;
			if (damagingActor is Projectile proj2)
			{
				damagerMessage = proj2.onDamage(damagable, owner);
				if (damagerMessage != null && damagerMessage.flinch.HasValue)
				{
					flinch = damagerMessage.flinch.Value;
				}
				if (damagerMessage != null && damagerMessage.damage.HasValue)
				{
					damage = damagerMessage.damage.Value;
				}
			}
			switch (projId)
			{
			case 27:
				damagerMessage = onCrystalDamage(damagable, owner, 1);
				break;
			case 326:
				damagerMessage = onCrystalDamage(damagable, owner, 1);
				break;
			case (int)ProjIds.AcidBurst:
				acidTime = 1;
				break;
			case (int)ProjIds.AcidBurstSmall:
				acidTime = 1;
				break;
			case (int)ProjIds.AcidBurstCharged:
				acidTime = 2;
				break;
			case (int)ProjIds.TSeahorseAcid1:
				acidTime = 1;
				break;
			case (int)ProjIds.TSeahorseAcid2:
				acidTime = 2;
				break;
			case (int)ProjIds.QuickHomesick:
				acidTime = 2;
				break;
			case 52:
				damagerMessage = onParasiticBombDamage(damagable, owner);
				break;
			case (int)ProjIds.StunShot:
			case (int)ProjIds.MK2StunShot:
			case (int)ProjIds.MorphMPowder:
				damagerMessage = onStunShotDamage(damagable, owner);
				break;
			case (int)NewProjIds.MegaCrush:
				//damagerMessage = onStunShotDamage(MegaCrush.stunTime, false, damagable, owner);
				break;
			case (int)NewProjIds.MegaCrushOverclock:
				damagerMessage = onStunShotDamage(MegaCrush.stunTime, false, damagable, owner);
				break;
			case (int)NewProjIds.EnemyTracer:
				damagerMessage = onTracerDamage(false, damagable, owner);
				break;
			case (int)NewProjIds.EnemyTracerOverclock:
				damagerMessage = onTracerDamage(true, damagable, owner);
				break;
			case (int)NewProjIds.Gadoken:
				damagerMessage = onStunShotDamage(0.7f, false, damagable, owner);
				break;
			case (int)NewProjIds.GadokenOverclock:
				damagerMessage = onStunShotDamage(0.44f, false, damagable, owner);
				if (character != null) {
					character.addBurnTime(owner, Gadoken.defaultObj, 1f);
				}
				break;
			case (int)ProjIds.Raijingeki:
				damagerMessage = onStunShotDamage(0.85f, false, damagable, owner);
				break;
			case (int)ProjIds.Raijingeki2:
				damagerMessage = onStunShotDamage(0.5f, false, damagable, owner);
				break;
			case (int)NewProjIds.SpreadShot:
				damagerMessage = onStunShotDamage(damagable, owner);
				break;
			}
			if (damagerMessage != null && damagerMessage.flinch.HasValue)
			{
				flinch = damagerMessage.flinch.Value;
			}
			if (damagerMessage != null && damagerMessage.damage.HasValue)
			{
				damage = damagerMessage.damage.Value;
			}
			if (projId == (int)ProjIds.ParasiticBomb && weakness) {
				damage = 1;
				weakness = false;
				flinch = 13;
				victim?.playSound("weakness");
			}
			if (projId == (int)ProjIds.ParasiticBombExplode && weakness) {
				damage = 3;
				weakness = false;
				flinch = 26;
				victim?.playSound("weakness");
			}
			/*
			if (projId == (int)ProjIds.StrikeChain && weakness) {
				damage += 1f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == (int)ProjIds.AcidBurst && weakness) {
				damage = 1f;
				weakness = true;
				//flinch = 26;
			}
			if (projId == (int)ProjIds.Tornado && weakness) {
				damage = 1f;
				weakness = true;
				flinch = 26;
			}
			if (projId == (int)ProjIds.GravityWell && weakness) {
				damage = 2f;
				weakness = true;
				flinch = 26;
			}
			if (projId == 325 && character != null && character.isCrystalized) {
				damage *= 2f;
			}*/
			if (character != null && damage > 0 && character.player != owner) {
				if (projId == (int)ProjIds.Shoryuken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.25m);
				}
				if (projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.25m);
				} 

				if (character.scannerDamageStacks > 0) {
					character.scannerDamageStacks -= 1;
					damage += 1;
				}
				if (projId != (int)ProjIds.Burn && !character.player.isKaiserSigma()) {
					character.subTankCooldown = Character.subTankCooldownMax;
				}
			}
			if (maverick != null && damage > 0 && maverick.player != owner) {
				if (projId == (int)ProjIds.Shoryuken) {
					damage = (float)Math.Floor((decimal)maverick.maxHealth * 0.25m);
				}
				if (projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)maverick.maxHealth * 0.25m);
				}

				if (maverick.scannerDamageStacks > 0) {
					maverick.scannerDamageStacks -= 1;
					damage += 1;
				}
				if (projId != (int)ProjIds.Burn) {
					maverick.subTankCooldown = Maverick.subTankCooldownMax;
				}
			}
			if (rideArmor != null && damage > 0 && rideArmor.player != owner) {
				if (projId == (int)ProjIds.Shoryuken) {
					damage = (float)Math.Floor((decimal)rideArmor.maxHealth * 0.25m);
				}
				if (projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)rideArmor.maxHealth * 0.25m);
				}

				if (rideArmor.scannerDamageStacks > 0) {
					rideArmor.scannerDamageStacks -= 1;
					damage += 1;
				}
				if (projId != (int)ProjIds.Burn) {
					rideArmor.subTankCooldown = RideArmor.subTankCooldownMax;
				}
			}
		}
		bool spiked = false;
		bool playHurtSound = false;
		if (character != null)
		{
			if (character.isRShieldActive &&
				damagingActor is Projectile proj &&
				damagingActor is not GenericMeleeProj
			) {
				bool isEfective = false;
				bool damageBlocked = false;
				float decAmount = damage;
				if (proj is ElectricSparkProj || proj is ElectricSparkProjCharged ||
					proj is PlasmaGunProj || projId == (int)ProjIds.SparkMSpark
				) {
					isEfective = true;
				}
				if (isEfective) {
					damageBlocked = true;
					 decAmount = damage * 1.5f;
				} else if (Damager.isArmorPiercing(projId)) {
					decAmount = damage * 0.5f;
				} else {
					damageBlocked = true;
					 decAmount = damage;
				}
				character.chargedRollingShieldProj.DecAmmo(decAmount, hitCooldown, projId + "_" + owner.id);
				RPC.decShieldAmmo.sendRpc(
					(byte)character.player.id,
					decAmount, hitCooldown,
					(byte)owner.id, (short)projId
				);
				if (owner.ownedByLocalPlayer && proj.shouldShieldBlock && damageBlocked) {
					proj.destroySelf();
					return true;
				}
				if (damageBlocked) {
					return true;
				}
			}
			if (!character.player.isZero &&
				(damagingActor as Projectile)?.flinchOnGuard == false &&
				character.sprite.name.Contains("block")
			) {
				flinch = 0;
			}
			if (character.player.isZero &&
				character.sprite.name == "zero_block" &&
				hitFromFront(character, damagingActor, owner, projId)
			) {
				if (!isArmorPiercing(projId)) {
					damage--;
					if (damage < 1) {
						damage = 0;
					} else {
						damage = MathF.Ceiling(damage / 2f);
					}
					if (damage <= 0) {
						damage = 0;
						character.playSound("ding");
					}
					flinch = 0;
				} else if ((damagingActor as Projectile)?.flinchOnGuard == false) {
					flinch = 0;
				}
			}
			if (character.player.isSigma && projId == (int)ProjIds.BeastKiller && character.player.isTagTeam()) {
				flinch = 13;
			}
			bool isStompWeapon = false;
			if ((weaponKillFeedIndex == 19 || // MechStompWeapon
				weaponKillFeedIndex == 58 || // MechKangarooStompWeapon
				weaponKillFeedIndex == 51 | // MechFrogStompWeapon
				weaponKillFeedIndex == 59 || // MechHawkStompWeapon
				weaponKillFeedIndex == 60 || // MechGoliathStompWeapon
				weaponKillFeedIndex == 177 // MechDevilBearStompWeapon
				) && projId != (int)ProjIds.MechFrogStompShockwave
			) {
				isStompWeapon = true;
			}
			if (projId == (int)ProjIds.FlameMStomp ||
				projId == (int)ProjIds.TBreaker ||
				projId == (int)ProjIds.SparkMStomp ||
				projId == (int)ProjIds.WheelGStomp ||
				projId == (int)ProjIds.GBeetleStomp ||
				projId == (int)ProjIds.TunnelRStomp ||
				projId == (int)ProjIds.Sigma3KaiserStomp ||
				projId == (int)ProjIds.BBuffaloStomp ||
				projId == (int)NewProjIds.GatorStomp
			) {
				isStompWeapon = true;
			}
			if (projId == (int)NewProjIds.RideStomp) {
				isStompWeapon = true;
			}
			if (isStompWeapon) {
				character.flattenedTime = flinch / 26f;
				playHurtSound = true;
				if (projId != (int)ProjIds.TBreaker && weaponKillFeedIndex != 59) {
					flinch = 0;
				}
				if (character.ownedByLocalPlayer && character.vel.y < 0) {
					character.vel.y *= 0.25f;
				}
			}
			if (character.charState is SwordBlock)
			{
				weakness = false;
			}
			if (character.isAlwaysHeadshot() && (projId == 198 || projId == 199))
			{
				damage *= 1.5f;
				playHurtSound = true;
			}
			if (character.ownedByLocalPlayer && (
				character.charState.superArmor ||
				character.isInvincible(owner, projId) ||
				character.isSemiInvincible(owner, projId)
			)) {
				flinch = 0;
			}
			switch (projId)
			{
			case 15:
				character.addBurnTime(owner, new FireWave(), 1f, 3);
				break;
			case 16:
				character.addBurnTime(owner, new FireWave(), 1f, 2);
				break;
			case 17:
				character.addBurnTime(owner, new FireWave(), 2f, 2);
				break;
			case 43:
				character.addBurnTime(owner, new SpeedBurner(null), 1f);
				break;
			case 46:
				if (character != owner.character)
				{
					character.addBurnTime(owner, new SpeedBurner(null), 0.5f);
				}
				break;
			case 179:
			case 180:
				character.addBurnTime(owner, new Napalm(NapalmType.FireGrenade), 1f);
				break;
			case 104:
				character.addBurnTime(owner, new RyuenjinWeapon(owner), 2f);
				break;
			case 229:
				character.addBurnTime(owner, new FlameBurner(0), 0.5f, 4);
				break;
			case 231:
				character.addBurnTime(owner, new FlameBurner(0), 1f);
				break;
			case 233:
				character.addBurnTime(owner, new FlameBurner(0), 2f, 6);
				break;
			case 112:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 0.5f);
				break;
			case 113:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 0.5f);
				break;
			case 140:
				character.addBurnTime(owner, new DropKickWeapon(null), 0.5f);
				break;
			case 266:
				character.addBurnTime(owner, new FlameMFireballWeapon(), 1f);
				break;
			case 271:
				character.addBurnTime(owner, new FlameMOilFireWeapon(), 8f);
				break;
			case 272:
				character.addBurnTime(owner, new VelGFireWeapon(), 0.5f);
				break;
			case 237:
				character.addBurnTime(owner, new WolfSigmaHeadWeapon(), 3f);
				break;
			case 191:
				character.addBurnTime(owner, new VileFlamethrower(VileFlamethrowerType.WildHorseKick), 0.5f);
				break;
			case 311:
				character.addBurnTime(owner, FlameStag.getWeapon(), 1f);
				break;
			case 309:
				character.addBurnTime(owner, FlameStag.getUppercutWeapon(null), 0.5f);
				break;
			case 382:
				character.addBurnTime(owner, new Weapon(WeaponIds.DrDopplerGeneric, 156), 1f);
				break;
			case 387:
				character.addBurnTime(owner, new Sigma3FireWeapon(), 0.5f);
				break;
			}
			switch (projId)
			{
			case (int)ProjIds.IceGattling:
				character.addIgFreezeProgress(0.5f, 1, 0.75f);
				break;
			case (int)ProjIds.IceGattlingHeadshot:
				character.addIgFreezeProgress(0.5f, 1, 0.75f);
				break;
			case (int)ProjIds.IceGattlingHyper:
				character.addIgFreezeProgress(0.26f, 1, 0.5f);
				break;
			// This one is unused...
			case (int)ProjIds.Hyouretsuzan:
				character.addIgFreezeProgress(3f, 1);
				break;
			case (int)ProjIds.Hyouretsuzan2:
				if (character.freezeInvulnTime <= 0f && character.charState is not Frozen
					&& !character.isCCImmuneHyperMode() && !character.isInvulnerable() &&
					!character.grounded
				) {
					character.freeze(1);
					flinch = 0;
				} else {
					character.addIgFreezeProgress(2f, 1, 0.5f);
				}
				break;
			case (int)ProjIds.VelGIce:
				character.addIgFreezeProgress(2f, 1, 0.5f);
				break;
			case (int)ProjIds.BBuffaloBeam:
				character.freeze(1);
				break;
			case (int)ProjIds.PlasmaGun:
				//character.barrierCooldown = 3f;
				//character.barrierTime = 0f;
				break;
			case (int)ProjIds.ShotgunIce:
				character.addIgFreezeProgress(2f, 0.5f, 1.75f);
				break;
			case (int)ProjIds.ShotgunIceCharged:
				character.addIgFreezeProgress(3.25f, 1.25f, 0.25f);
				break;
			case (int)ProjIds.ChillPIceBlow:
				character.addIgFreezeProgress(3f, 1, 1.75f);
				break;
			case (int)ProjIds.HyorogaProj:
				character.addIgFreezeProgress(1.5f, 1);
				break;
			case (int)ProjIds.HyorogaSwing:
				character.addIgFreezeProgress(4f, 1);
				break;
			case (int)ProjIds.SeaDragonRage:
				character.addIgFreezeProgress(1.5f, 1f, 0.25f);
				break;
			case 209:
				if (damagingActor != null)
				{
					character.splashLaserKnockback(damagingActor.deltaPos);
				}
				break;
			case 199:
				if (damagingActor != null)
				{
					character.splashLaserKnockback(damagingActor.deltaPos);
				}
				break;
			case 134:
			case 161:
			case 268:
				if (character.grounded)
				{
					character.changeState(new KnockedDown((!(character.pos.x < damagingActor?.pos.x)) ? 1 : (-1)), forceChange: true);
				}
				break;
			case 160:
				if (!character.grounded)
				{
					character.vel.y += 300f;
					spiked = true;
				}
				break;
			case (int)NewProjIds.SnowRiderProj:
				character.addIgFreezeProgress(1.75f, 1);
				break;
			case (int)ProjIds.ChillPIceShot:
				character.addIgFreezeProgress(2f, 0.5f, 1.5f);
				break;	
			case (int)ProjIds.ChillPIcePenguin:
				character.addIgFreezeProgress(1.75f, 1);
				break;	
			case (int)ProjIds.ChillPBlizzard:
				character.addIgFreezeProgress(0.01f, 1, 0.05f);
				break;	
			case (int)ProjIds.FrostShieldChargedGrounded:
				character.addIgFreezeProgress(3f, 0.5f);
				break;
			case (int)ProjIds.BBuffaloIceProj:
				character.addIgFreezeProgress(2f, 1);
				break;
			case (int)ProjIds.BBuffaloIceProjGround:
				character.addIgFreezeProgress(2f, 1);
				break;
			default:
				if (weaponIndex == 7 || weaponIndex == 164)
				{
					if (character.player.isX)
					{
						character.stingChargeTime = 0f;
					}
					break;
				}
				switch (projId)
				{
				case 269:
					character.addOilTime(owner, 8f);
					character.playSound("flamemOil");
					break;
				case (int)ProjIds.DarkHold:
					character.addDarkHoldTime(owner, 1.5f);
					break;
				case 324:
					character.addInfectedTime(owner, 4f);
					break;	
				case 401:
					character.addInfectedTime(owner, damage);
					break;
				}
				break;
			}
			if (owner != null && owner.character?.isNightmareZeroBS.getValue() == true)
			{
				character.addInfectedTime(owner, damage);
			}
			if (projId == (int)NewProjIds.MegaCrush) {
				character.addInfectedTime(owner, 5);
			}
			if (projId == (int)NewProjIds.MegaCrushOverclock) {
				character.addInfectedTime(owner, 6);
			}
			if (projId == (int)NewProjIds.CurseBullet) {
				character.addInfectedTime(owner, damage);
			}
			// Weakness system for X.
			if (character.player.isX && (weakness || character.checkMaverickWeakness((ProjIds)projId))) {
				weakness = true;
				// Weakness flinch scaling.
				if (weakness &&
					!character.charState.superArmor &&
					!character.isInvincible(owner, projId) &&
					!character.isSemiInvincible(owner, projId)
				) {
					if (flinch < 4) { flinch = 4; }
					else if (flinch < 12) { flinch = 12; }
					else if (flinch < 26) { flinch = 26; }
					else { flinch = 36; }
				}
			}
			// ----------------------------------------
			// Flinch calculation;
			float flinchCooldown = 0f;
			int flinchCooldownId = projId;
			if (projId == (int)ProjIds.SpoiledBrat || projId == (int)ProjIds.InfinityGig) {
				flinchCooldownId = (int)ProjIds.RocketPunch;
			}
			if (projectileFlinchCooldowns.ContainsKey(flinchCooldownId) && flinch > 0) {
				flinchCooldown = projectileFlinchCooldowns[flinchCooldownId];
			}
			// ----------------------------------------
			// BZ Flinch used to be calculated here.
			if (owner?.character != null && owner.character.isBlackZero()) {
				flinchCooldown = 0;
			}
			// Check for flinch cooldown.
			if (flinchCooldown > 0f) {
				int[] flinchKeys = getFlinchKeyFromProjId(flinchCooldownId);
				// Apply cooldown only if main Key;
				if (character.flinchCooldown.GetValueOrDefault(flinchKeys[0]) > 0) {
					flinch = 0;
				} else {
					for (int i = 0; i < flinchKeys.Length; i++) {
						character.flinchCooldown[flinchKeys[i]] = flinchCooldown;
					}
				}
			}
			// Force flinch check.
			bool forceFlinch = alwaysFlinch(projId);
			// Backshield;
			if (character.isVileMK2 &&
				damage > 0f &&
				!isArmorPiercing(projId) &&
				hitFromBehind(character, damagingActor, owner, projId)
			) {
				damage -= 1;
				flinch = reduceFlinch(flinch);
				if (damage < 1) {
					damage = 0;
					if (flinch > 0) {
						forceFlinch = true;
					} else {
						character.playSound("ding");
					}
				}
			}
			if (character.isSemiInvincible(owner, projId) && (damage > 0f || flinch > 0 && forceFlinch)) {
				damage = 0;
				flinch = 0;
				forceFlinch = false;
				character.playSound("ding");
			}
			if (damage > 0f || flinch > 0 && forceFlinch) {
				bool isShotgunIceAndFrozen = character.sprite.name.Contains("frozen") && weaponKillFeedIndex == 8;
				if (flinch > 0 && !isShotgunIceAndFrozen) {
					float miniFlinchTime = 0f;
					if (weakness) {
						victim?.playSound("weakness"); 
					}/* else if (getIsMiniFlinch(projId)) {
						miniFlinchTime = 0.1f;
						victim?.playSound("hit");
					}*/ else {
						victim?.playSound("hurt");
					}
					int hurtDir2 = -character.xDir;
					if (damagingActor != null) {
						if (hitFromBehind(character, damagingActor, owner, projId)) {
							hurtDir2 = character.xDir;
						}
					}
					if (projId == (int)ProjIds.GravityWellCharged) {
						hurtDir2 = 0;
					}
					Point? spikeSpeed = null;
					if (noFlinchPush) {
						spikeSpeed = new Point(0, -100);
					}
					character.setHurt(hurtDir2, flinch, miniFlinchTime, spiked, spikeSpeed);
					if (weaponKillFeedIndex != 18)
					{
					}
				}
				else if (weakness){
					victim?.playSound("weakness"); 
				}
				else if (playHurtSound || weaponKillFeedIndex == 18 || (projId == 211 && damage > 1f) || ((projId == 213 || projId == 214) && damage > 2f) || ((projId == 201 || projId == 202) && damage > 8f))
				{
					victim?.playSound("hurt");
				}
				else if (damage > 0) {
					victim?.playSound("hit");
				}

				if (damage > 0 && character.ownedByLocalPlayer && character.player.isVile &&
					character.player.hasModule(VileModuleIds.InfernalCapacity)
				) {
					VileWeaponSystem vws = character.player.weapons.First(
						(Weapon wp) => wp is VileWeaponSystem
					) as VileWeaponSystem;
					if (vws != null) {
						vws.reduceAllWeaponsCooldown(0.2f * damage);
					}
				}
			}
			if (damage > 0 && projId != (int)ProjIds.Burn && character.player.isKaiserSigma()) {
				character.subTankCooldown = Character.subTankCooldownMax;
			}
		}
		else if (rideArmor != null)
		{
			float rideFlinch = flinch;
			if (projId == (int)ProjIds.BeastKiller) {
				rideFlinch = 26;
				damage += 1;
			}
			float tempPush = 0;
			if (flinch > 0 && rideArmor.ownedByLocalPlayer && owner != null) {
				tempPush = 240f * (rideFlinch / 26f);
			}
			if (tempPush > System.Math.Abs(rideArmor.xFlinchPushVel)) {
				float pushDirection = -victim.xDir;
				if (owner != null && owner.character != null) {
					if (victim.pos.x > owner.character.pos.x) pushDirection = 1;
					if (victim.pos.x < owner.character.pos.x) pushDirection = -1;
				}
				rideArmor.xFlinchPushVel = pushDirection * tempPush;
			}
			if (rideArmor.isSemiInvincible(owner, projId)) {
				character.playSound("ding");
				damage = 0;
				flinch = 0;
			}
			if (damage > 0f) {
				victim.playSound("hurt");
			}
			if (damage > 0 || flinch > 0) {
				rideArmor.playHurtAnim();
			}
		}
		else if (maverick != null) {
			if (projId == (int)ProjIds.BeastKiller) {
				if (maverick.commandMode == (int)MaverickModeId.TagTeam) {
					flinch = 13;
				} else {
					damage += 1;
				}
			}
			if (!weakness && maverick.isTough) {
				flinch = reduceFlinch(flinch);
			}
			if (maverick.state.superArmor ||
				maverick.isInvincible(owner, projId) ||
				maverick.isSemiInvincible(owner, projId)
			) {
				flinch = 0;
			}
			bool isOnFlinchCooldown = false;
			if (flinch > 0) {
				float flinchCooldownTime = 0;
				if (maverick.commandMode == (int)MaverickModeId.Puppeteer) {
					flinchCooldownTime = 0.75f;
				}
				int[] flinchKeys = getFlinchKeyFromProjId(projId);
				if (projectileFlinchCooldowns.GetValueOrDefault(projId) > flinchCooldownTime) {
					flinchCooldownTime = projectileFlinchCooldowns.GetValueOrDefault(projId);
				}
				if (flinchCooldownTime > 0) {
					if (maverick.flinchCooldown.GetValueOrDefault(flinchKeys[0]) > 0) {
						isOnFlinchCooldown = true;
					} else {
						for (int i = 0; i < flinchKeys.Length; i++) {
							maverick.flinchCooldown[flinchKeys[i]] = flinchCooldownTime;
						}
					}
				}
			}
			weakness = maverick.checkWeakness(
				damagingActor,
				(WeaponIds)weaponIndex,
				(ProjIds)projId,
				out var newState,
				owner
			);
			// Weakness damage for 0 dmg weapons.
			if (weakness && (
				projId == (int)ProjIds.CrystalHunter ||
				projId == (int)ProjIds.CSnailCrystalHunter
			)) {
				if (damage <= 0) { damage = 1f; }
			}
			if (weakness && (
				projId == (int)ProjIds.AcidBurst ||
				projId == (int)ProjIds.TSeahorseAcid1 ||
				projId == (int)ProjIds.TSeahorseAcid2
			)) {
				if (damage <= 0) { damage = 1f; }
			}
			if (weakness && projId == (int)ProjIds.ParasiticBomb) {
				if (damage <= 0) { damage = 1f; }
			}
			if (newState != null && !isOnFlinchCooldown && maverick.ownedByLocalPlayer) {
				maverick.changeState(newState, ignoreCooldown: true);
				flinch = 0;
			}
			// Always flinch check;
			bool forceFlinch = alwaysFlinch(projId);
			// Weakness flinch scaling.
			if (newState == null &&
				weakness &&
				!maverick.state.superArmor &&
				!maverick.isInvincible(owner, projId) &&
				!maverick.isSemiInvincible(owner, projId)
			) {
				if (flinch < 4) { flinch = 4; }
				else if (flinch < 12) { flinch = 12; }
				else if (flinch < 26) { flinch = 26; }
				else { flinch = 36; }
			}
			// Backshield if not weakness if applied.
			else {
				if (maverick is GravityBeetle gb &&
					!isArmorPiercing(projId) &&
					hitFromBehind(maverick, damagingActor, owner, projId)
				) {
					flinch = reduceFlinch(flinch);
					if (damage > 0) {
						damage -= 1;
						if (damage < 1f) {
							damage = 0;
							if (flinch > 0) {
								forceFlinch = true;
							} else {
								maverick.playSound("ding");
							}
						}
					}
				}
				if (maverick is ArmoredArmadillo aa &&
					!aa.hasNoArmor() &&
					!isArmorPiercingOrElectric(projId) &&
					(maverick.sprite.name == "armoreda_roll" ||
					hitFromBehind(maverick, damagingActor, owner, projId)
				)) {
					flinch = reduceFlinch(flinch);
					if (damage > 0) {
						damage = MathF.Floor(damage * 0.5f);
						if (damage < 1f) {
							damage = 0;
							if (flinch > 0) {
								forceFlinch = true;
							} else {
								maverick.playSound("ding");
							}
						}
					}
				}
				if (maverick.sprite.name == "armoreda_block" &&
					damage > 0f && !isArmorPiercingOrElectric(projId) &&
					hitFromFront(maverick, damagingActor, owner, projId)
				) {
					if (maverick.ownedByLocalPlayer && damage > 2f && damagingActor is Projectile proj && proj.shouldVortexSuck && proj.destroyOnHit) {
						maverick.changeState(new ArmoredAGuardChargeState(damage * 2f));
					}
					flinch = 0;
					damage = 0f;
					maverick.playSound("ding");
					if (owner.isZero && owner.character != null && owner.ownedByLocalPlayer && !owner.character.isHyperZeroClangImmue() && (projId == 92 || projId == 93 || projId == 94 || projId == 95)) {
						owner.character.changeState(new ZeroClang(-owner.character.xDir));
					}
				}
			}
			// Apply flinch reduction if no weakness is used.
			if (!weakness && flinch > 8 && (
				maverick.commandMode == (int)MaverickModeId.Puppeteer
			)) {
				if (flinch <= 14) { flinch = 8; }
				else if (flinch <= 28) { flinch = 16; }
				else { flinch = 24; }
			}
			if (maverick.isSemiInvincible(owner, projId) && (damage > 0f || flinch > 0 && forceFlinch)) {
				damage = 0;
				flinch = 0;
				forceFlinch = false;
				maverick.playSound("ding");
			}
			// Flinch state.
			if (damage > 0f || flinch > 0 && forceFlinch) {
				if (maverick is CrystalSnail snail && snail.isShieldGuard) {
					victim.playSound("ding");
				} else if (flinch > 0 && !isOnFlinchCooldown) {
					if (weakness) {
						victim.playSound("weakness");
					} else {
						if (flinch <= 4) {
							victim.playSound("hit");
						} else {
							victim?.playSound("hurt");
						}
					}
					if (newState == null) {
						int hurtDir = -maverick.xDir;
						if (damagingActor != null) {
							if (hitFromFront(maverick, damagingActor, owner, projId)) {
								hurtDir = -maverick.xDir;
							} else {
								hurtDir = maverick.xDir;
							}
						}
						if (maverick.ownedByLocalPlayer) {
							maverick.changeState(new MHurt(hurtDir, flinch), ignoreCooldown: true);
						}
					}
				} else if (damage > 0) {
					victim.playSound("hit");
				}
			}
		}
		else if (damage > 0f) {
			if (!damagable.isSemiInvincible(owner, projId)) {
				victim?.playSound("hit");
			} else {
				victim.playSound("ding");
			}
		}
		if (damagable.isSemiInvincible(owner, projId)) {
			return true;
		}
		if (damage > 0 && !isDot(projId) && (character != null || rideArmor != null || maverick != null)) {
			owner.activateAltStCooldown();
		}
		if ((character != null || rideArmor != null || maverick != null) && (
			projId == (int)ProjIds.CrystalHunter ||
			projId == (int)ProjIds.StunShot ||
			projId == (int)ProjIds.ParasiticBomb ||
			projId == (int)NewProjIds.VoltTornadoMK2 ||
			projId == (int)ProjIds.MorphMPowder ||
			projId == (int)ProjIds.AcidBurst ||
			projId == (int)ProjIds.AcidBurstSmall ||
			projId == (int)ProjIds.AcidBurstCharged ||
			projId == (int)ProjIds.TSeahorseAcid1 ||
			projId == (int)ProjIds.TSeahorseAcid2
		)) {
			owner.activateAltStCooldown();
		}
		if (damage > 0f && (character == null || !character.isDarkHoldBS.getValue())) {
			victim.addRenderEffect(RenderEffectType.Hit, 0.05f, 0.1f);
		}
		float finalDamage = damage * owner.getDamageModifier();
		if (finalDamage > 0f && character != null && character.ownedByLocalPlayer && character.charState is XUPParryStartState parryState && parryState.canParry() && !isDot(projId)) {
			parryState.counterAttack(owner, damagingActor, Math.Max(finalDamage * 2f, 4f));
			return true;
		}
		if (finalDamage > 0f &&
			character != null && character.ownedByLocalPlayer &&
			character.charState is KKnuckleParryStartState parryState2 &&
			parryState2.canParry(damagingActor) && !isDot(projId)
		) {
			parryState2.superArmor = true;
			parryState2.removeOnce = true;
			parryState2.counterAttack(owner, damagingActor, damage);
			return true;
		}
		damagable.applyDamage(owner, weaponKillFeedIndex, finalDamage, projId);
		if (acidTime > 0 && character != null) {
			onAcidDamage(damagable, owner, acidTime);
		}
		return true;
	}

	private static bool getIsMiniFlinch(int projId)
	{
		if (projId != 20 && projId != 56 && projId != 57 && projId != 55 && projId != 173 && projId != 207 && projId != 208 && projId != 221 && projId != 222 && projId != 223 && projId != 224 && projId != 275 && projId != 352 && projId != 380)
		{
			return projId == 200; 
		}
		return true;
	}

	public static bool isArmorPiercingOrElectric(int? projId)
	{
		if (!isArmorPiercing(projId))
		{
			return isElectric(projId);
		}
		return true;
	}

	public static bool isArmorPiercing(int? projId)
	{
		if (!projId.HasValue) {
			return false;
		}
		if (projId == (int)NewProjIds.SelfDmg ||
			projId == (int)ProjIds.AcidBurst ||
			projId == (int)ProjIds.AcidBurstCharged ||
			projId == (int)ProjIds.AcidBurstSmall ||
			projId == (int)ProjIds.TSeahorseAcid1 ||
			projId == (int)ProjIds.TSeahorseAcid2 ||
			projId == (int)ProjIds.SpiralMagnum ||
			projId == (int)ProjIds.AssassinBullet ||
			projId == (int)ProjIds.AssassinBulletQuick ||
			projId == (int)ProjIds.VileMK2Grab ||
			projId == (int)ProjIds.UPGrab ||
			projId == (int)ProjIds.LaunchODrain ||
			projId == (int)ProjIds.DistanceNeedler ||
			//projId == (int)ProjIds.Raijingeki ||
			//projId == (int)ProjIds.Raijingeki2 ||
			projId == (int)ProjIds.CFlasher ||
			projId == (int)ProjIds.AcidBurstPoison || 
			projId == (int)ProjIds.MetteurCrash ||
			projId == (int)NewProjIds.VileMK2GrabDrain ||
			projId == (int)ProjIds.GravityWell
		) {
			return true;
		}
		return false;
	}

	public static bool isDot(int? projId)
	{
		if (!projId.HasValue) {
			return false;
		}
		if (projId == (int)ProjIds.AcidBurstPoison || projId == (int)ProjIds.Burn) {
			return true;
		}
		return false;
	}

	public static bool isElectric(int? projId)
	{
		if (projId != 20 && projId != 21 && projId != 55 && projId != 56 && projId != 57 && projId != 58 && projId != 107 && projId != 108 && projId != 105 && projId != 173 && projId != 220 && projId != 221 && projId != 222 && projId != 223 && projId != 224 && projId != 248 && projId != 240 && projId != 275 && projId != 276)
		{
			return projId == 294;
		}
		return true;
	}

	private static int[] getFlinchKeyFromProjId(int projId)
	{
		

		if (projId == (int)ProjIds.TriadThunder ||
			projId == (int)ProjIds.TriadThunderBall ||
			projId == (int)ProjIds.TriadThunderBeam
		) {
			return new int[] { (int)ProjIds.TriadThunder };
		}
		if (projId == (int)NewProjIds.ZBuster3k) {
			return new int[] {
				(int)NewProjIds.ZBuster3k,
				(int)NewProjIds.ZBuster2k,
				(int)NewProjIds.ZBuster1k
			};
		}
		else if (projId == (int)NewProjIds.ZBuster2k) {
			return new int[] {
				(int)NewProjIds.ZBuster2k,
				(int)NewProjIds.ZBuster1k
			};
		}
		return new int[] { projId };
	}

	private static int[] getSharedCooldownFromId(int projId) {
		return null;
	}

	public static bool hitFromBehind(Actor actor, Actor damager, Player projOwner, int projId) {
		return hitFromSub(
			actor, damager,
			projOwner, projId,
			delegate(Actor actor, float deltaX) {
				if (deltaX != 0 && (
					actor.xDir == -1 && deltaX < 0 ||
					actor.xDir == 1 && deltaX > 0
				)) {
					return true;
				}
				return false;
			},
			delegate(Actor actor, Point damagePos) {
				if (actor.pos.x == damagePos.x ||
					actor.pos.x < damagePos.x + 2 && actor.xDir == -1 ||
					actor.pos.x > damagePos.x - 2 && actor.xDir == 1	
				) {
					return true;
				}
				return false;
			}
		);
	}

	public static bool hitFromFront(Actor actor, Actor damager, Player projOwner, int projId) {
		return hitFromSub(
			actor, damager,
			projOwner, projId,
			delegate(Actor actor, float deltaX) {
				if (deltaX != 0f && (
					actor.xDir == -1 && deltaX > 0f ||
					actor.xDir == 1 && deltaX < 0f
				)) {
					return true;
				}
				return false;
			},
			delegate(Actor actor, Point damagePos) {
				if (actor.pos.x == damagePos.x ||
					actor.pos.x > damagePos.x - 2 && actor.xDir == -1 ||
					actor.pos.x < damagePos.x + 2 && actor.xDir == 1
				) {
					return true;
				}
				return false;
			}
		);
	}

	private static bool hitFromSub(
		Actor actor, Actor damager, Player projOwner, int projId,
		Func<Actor, float, bool>checkDelta,
		Func<Actor, Point, bool>checkPos
	) {
		if (projId >= 0 && (
			damager is not Projectile ||
			projId == (int)ProjIds.Burn ||
			projId == (int)NewProjIds.SelfDmg ||
			projId == (int)NewProjIds.VileSharpnel ||
			projId == (int)ProjIds.Napalm ||
			projId == (int)ProjIds.Napalm2Flame ||
			projId == (int)ProjIds.MaroonedTomahawk ||
			projId == (int)ProjIds.AcidBurstPoison
		)) {
			return false;
		}
		if (damager is Projectile &&
			damager is not GenericMeleeProj &&
			projId != (int)ProjIds.SigmaSlash
		) {
			if (damager.deltaPos.x != 0) {
				if (checkDelta(actor, damager.deltaPos.x)) {
					return true;
				} else {
					return false;
				}
			}
		}
		// Calculate based on other values if speed is 0.
		Point? damagePos = null;

		if (damager is GenericMeleeProj gmp && gmp.owningActor != null) {
			damagePos = gmp.owningActor.pos;
		}
		else if (projOwner.character != null && (
			projId == (int)ProjIds.PlasmaGun ||
			projId == (int)ProjIds.PlasmaGun2 ||
			projId == (int)ProjIds.PlasmaGun2Hyper ||
			projId == (int)ProjIds.FlameBurner ||
			projId == (int)ProjIds.FlameBurnerHyper ||
			projId == (int)ProjIds.RayGun2 ||
			projId == (int)ProjIds.TriadThunder ||
			projId == (int)ProjIds.TriadThunderBall ||
			projId == (int)ProjIds.TriadThunderQuake ||
			projId == (int)ProjIds.Rekkoha ||
			projId == (int)NewProjIds.VileSharpnel ||
			projId == (int)ProjIds.ShotgunIceCharged ||
			projId == (int)ProjIds.BubbleSplashCharged ||
			projId == (int)ProjIds.SigmaSlash
		)) {
			damagePos = projOwner.character.pos;
		}
		else if (damager is Projectile prj && prj.hitboxActor != null && !prj.hitboxActor.destroyed) {
			damagePos = prj.hitboxActor.pos;
		}
		else if (damager is GenericMeleeProj && projOwner.character != null) {
			damagePos = projOwner.character.pos;
		}
		else if (damager is not GenericMeleeProj) {
			damagePos = damager.pos;
		}

		// Call function if pos is not null.
		if (damagePos != null && checkPos(actor, damagePos.Value)) {
			return true;
		}
		return false;
	}

	private static bool isVictimImmuneToQuake(Actor victim)
	{
		if (victim is CrackedWall)
		{
			return false;
		}
		if (!victim.grounded)
		{
			return true;
		}
		if (victim is Character chr && chr.charState is WallSlide)
		{
			return true;
		}
		return false;
	}

	public static DamagerMessage onCrystalDamage(IDamagable damagable, Player attacker, int crystalTime)
	{
		if (damagable is Character character && character.ownedByLocalPlayer && character.canCrystalize())
		{
			character.vel.y = 0f;
			character.changeState(new Crystalized(crystalTime), forceChange: true);
		}
		return null;
	}

	public static DamagerMessage onAcidDamage(IDamagable damagable, Player attacker, float acidTime)
	{
		if (damagable is Character chara) {
			chara.addAcidTime(attacker, acidTime);
		}
		return null;
	}

	public static bool unassistable(int? projId)
	{
		if (projId == (int)ProjIds.Burn ||
			projId == (int)ProjIds.Tornado ||
			//projId == (int)ProjIds.VoltTornado ||
			//projId == (int)ProjIds.VoltTornadoHyper ||
			projId == (int)ProjIds.SpiralMagnumScoped ||
			projId == (int)ProjIds.FlameBurner ||
			projId == (int)ProjIds.FlameBurner2 || 
			projId == (int)ProjIds.FlameBurnerHyper ||
			//projId == (int)ProjIds.BoomerangCharged ||
			projId == (int)ProjIds.Napalm2Flame ||
			//projId == (int)ProjIds.Napalm2Wall ||
			projId == (int)ProjIds.TunnelFang ||
			projId == (int)ProjIds.TunnelFang2 ||
			//projId == (int)ProjIds.GravityWell ||
			projId == (int)ProjIds.SpinWheel
			//projId == (int)ProjIds.DistanceNeedler ||
			//projId == (int)ProjIds.TriadThunder ||
			//projId == (int)ProjIds.TriadThunderBeam ||
			//projId == (int)ProjIds.RayGun2 ||
			//projId == (int)ProjIds.Napalm ||
			//projId == (int)ProjIds.CircleBlaze ||
			//projId == (int)ProjIds.CircleBlazeExplosion ||
			//projId == (int)ProjIds.GLauncher ||
			//projId == (int)ProjIds.GLauncherSplash
			// projId == (int)ProjIds.BoundBlaster2
			// projId == (int)ProjIds.NapalmSplashHit
		) {
			return true;
		}
		return false;
	}

	public static DamagerMessage onParasiticBombDamage(IDamagable damagable, Player attacker)
	{
		if (damagable is Character chr && chr.ownedByLocalPlayer && !chr.hasParasite)
		{
			chr.addParasite(attacker);
			chr.playSound("parasiteBombLatch", forcePlay: false, sendRpc: true);
		}
		return null;
	}

	public static DamagerMessage onStunShotDamage(IDamagable damagable, Player attacker)
	{
		if (damagable is Character character && !character.isInvulnerable() && !(character.charState is Hurt) && !(character.charState is Die) && character.player.alliance != attacker.alliance && !(character.charState is Stunned))
		{
			character.changeState(new Stunned(), forceChange: true);
		}
		return null;
	}

	public static DamagerMessage onStunShotDamage(float time, bool mashEnabled, IDamagable damagable, Player attacker)
	{
		var character = damagable as Character;
		if (character is null) {
			return null;
		}
		if (!character.isInvulnerable()
			&& character.charState is not Hurt
			&& character.charState is not Die
			&& character.player.alliance != attacker.alliance
		) {
			DamagerMessage retVal = new();

			if (character.charState is not Stunned && character.stunInvulnTime <= 0) {
				character.changeState(new Stunned(time, mashEnabled), forceChange: true);
				retVal.flinch = 0;
			} else if (character.charState is Stunned) {
				retVal.flinch = 0;
			}
			return retVal;
		}
		return null;
	}

	public static DamagerMessage onTracerDamage(bool isOverclock, IDamagable damagable, Player attacker) {
		int stacks = EnemyTracerProj.normalStacks;
		if (isOverclock) {
			stacks = EnemyTracerProj.overclockStacks;
		}

		if (damagable is Character character && character.scannerDamageStacks < stacks) {
			character.scannerDamageStacks = stacks;
		}
		if (damagable is Maverick maverick && maverick.scannerDamageStacks < stacks) {
			maverick.scannerDamageStacks = stacks;
		}
		if (damagable is RideArmor ride && ride.scannerDamageStacks < stacks) {
			ride.scannerDamageStacks = stacks;
		}
		return null;
	}

	public static bool canDamageFrostShield(int projId)
	{
		if (CrackedWall.canDamageCrackedWall(projId, null) != 0f)
		{
			return true;
		}
		return projId switch
		{
			15 => true, 
			17 => true, 
			43 => true, 
			46 => true, 
			179 => true, 
			181 => true, 
			104 => true, 
			229 => true, 
			231 => true, 
			233 => true, 
			112 => true, 
			113 => true, 
			266 => true, 
			271 => true, 
			272 => true, 
			237 => true, 
			191 => true, 
			_ => false, 
		};
	}

	public static bool isBoomerang(int? projId)
	{
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 22 && projId != 23)
		{
			return projId == 256;
		}
		return true;
	}

	public static bool isSonicSlicer(int? projId)
	{
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 37 && projId != 39 && projId != 38 && projId != 329)
		{
			return projId == 330;
		}
		return true;
	}

	public static (int, float) getMultiHitNum(int projId) {
		return projId switch {
			(int)NewProjIds.ZSaberSpin => (2, 0.066f),
			(int)ProjIds.EBlade => (3, 0.05f),
			(int)ProjIds.Raijingeki => (3, 0.1f),
			(int)ProjIds.Raijingeki2 => (2, 0.1f),
			(int)ProjIds.Rekkoha => (2, 0.25f),
			(int)NewProjIds.SpreadShot => (3, 0.05f),
			(int)ProjIds.BusterX3Proj2 => (2, 0),
			_ => (1, 10)
		};
	}

	public static int reduceFlinch(int flinch) {
		if (flinch <= 4) { flinch = 0; }
		else if (flinch <= 13) { flinch = 4; }
		else if (flinch <= 26) { flinch = 12; }
		else { flinch = 26; }

		return flinch;
	}

	public static bool alwaysFlinch(int projId) {
		if (projId == (int)NewProjIds.VoltTornadoMK2 ||
			projId == (int)NewProjIds.BusterForcePlasmaHit ||
			projId >= (int)NewProjIds.VileSharpnel && projId < (int)NewProjIds.SelfDmg
		) {
			return true;
		}
		return false;
	}
}
