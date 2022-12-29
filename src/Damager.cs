using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Damager
{
	public Player owner;

	public float damage;

	public float hitCooldown;

	public int flinch;

	public float knockback;

	public const float envKillDamage = 2000f;

	public const float switchKillDamage = 1000f;

	public const float headshotModifier = 2f;

	public static readonly Dictionary<int, float> projectileFlinchCooldowns = new Dictionary<int, float>
	{
		{ 19, 1f },
		{ 54, 2.25f },
		{ 55, 2.25f },
		{ 56, 2.25f },
		{ 202, 1f },
		{ 204, 1f },
		{ 18, 1f },
		{ 124, 1f },
		{ 126, 1f },
		{ 125, 1f },
		{ 141, 1f },
		{ 142, 1f },
		{ 70, 1f },
		{ 79, 1f },
		{ 138, 1f },
		{ 140, 1f },
		{ 139, 1f },
		{ 60, 1f },
		{ 114, 1f },
		{ 41, 1f },
		{ 264, 1f },
		{ 268, 0.9f },
		{ 272, 1f },
		{ 297, 1f },
		{ 284, 1f },
		{ 45, 0.5f },
		{ 255, 1f },
		{ 309, 1f },
		{ 277, 1f }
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
		if (projId == 66)
		{
			return false;
		}
		float newDamage = (overrideDamage.HasValue ? overrideDamage.Value : damage);
		int newFlinch = (overrideFlinch.HasValue ? overrideFlinch.Value : flinch);
		if (owner.character != null && owner.character.isBlackZero() && projId != 317)
		{
			if (owner.character.isNightshadeZero()) {
				newDamage = MathF.Ceiling(newDamage * 1.25f);
			}
			if (newFlinch < 4) { newFlinch = 4; }
			else if (newFlinch < 12) { newFlinch = 12; }
			else if (newFlinch < 26) { newFlinch = 26; }
		}
		if (victim is Character chr && chr.isCCImmuneHyperMode())
		{
			newFlinch = 0;
			weakness = false;
		}
		return applyDamage(owner, newDamage, hitCooldown, newFlinch, victim as Actor, weakness, weapon.index, weapon.killFeedIndex, actor, projId, sendRpc);
	}

	public static bool applyDamage(Player owner, float damage, float hitCooldown, int flinch, Actor victim, bool weakness, int weaponIndex, int weaponKillFeedIndex, Actor damagingActor, int projId, bool sendRpc = true)
	{
		if (victim is Character chr && chr.isInvulnBS.getValue())
		{
			return false;
		}
		if (projId == 58 && victim.ownedByLocalPlayer && isVictimImmuneToQuake(victim))
		{
			return false;
		}
		
		string[] key = new string[1];
		key[0] = projId + "_" + owner.id;
		if (projId == 101)
		{
			key[0] = 100 + "_" + owner.id;
		}
		else if (projId == 185)
		{
			key[0] = key + "_" + damagingActor?.netId;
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
		if (damagable == null)
		{
			return false;
		}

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
					projIdBytes[1]
				};
				RPC.applyDamage.sendRpc(byteParams.ToArray());
			}
		}
		if (owner.isDisguisedAxl && owner.character != null)
		{
			owner.character.disguiseCoverBlown = true;
		}
		if (damagable.isInvincible(owner, projId) && damage > 0f)
		{
			victim.playSound("ding");
			return true;
		}
		if (!damagable.canBeDamaged(owner.alliance, owner.id, projId))
		{
			return true;
		}
		if (damagable != null && !(damagable is CrackedWall) && owner != null && owner.isMainPlayer && projId != 50 && projId != 317)
		{
			owner.delaySubtank();
		}
		if (damagable is CrackedWall cw)
		{
			float? overrideDamage = CrackedWall.canDamageCrackedWall(projId, cw);
			if (overrideDamage.HasValue && overrideDamage == 0f)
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
			case 26:
				damagerMessage = onCrystalDamage(damagable, owner, 2);
				break;
			case 307:
				damagerMessage = onCrystalDamage(damagable, owner, 2);
				break;
			case (int)ProjIds.AcidBurst:
				damagerMessage = onAcidDamage(damagable, owner, 2f);
				break;
			case (int)ProjIds.AcidBurstSmall:
				damagerMessage = onAcidDamage(damagable, owner, 1f);
				break;
			case (int)ProjIds.AcidBurstCharged:
				damagerMessage = onAcidDamage(damagable, owner, 3f);
				break;
			case 51:
				damagerMessage = onParasiticBombDamage(damagable, owner);
				break;
			case 130:
			case 131:
			case 296:
				damagerMessage = onStunShotDamage(damagable, owner);
				break;
			case (int)NewProjIds.MegaCrush:
				damagerMessage = onStunShotDamage(MegaCrush.stunTime, false, damagable, owner);
				break;
			case (int)NewProjIds.MegaCrushOverclock:
				damagerMessage = onStunShotDamage(MegaCrush.stunTimeOverclock, false, damagable, owner);
				break;
			case (int)NewProjIds.EnemyTracer:
				damagerMessage = onTracerDamage(false, damagable, owner);
				break;
			case (int)NewProjIds.EnemyTracerOverclock:
				damagerMessage = onTracerDamage(true, damagable, owner);
				break;
			case (int)NewProjIds.Gadoken:
				damagerMessage = onStunShotDamage(1f, false, damagable, owner);
				break;
			case (int)NewProjIds.GadokenOverclock:
				damagerMessage = onStunShotDamage(0.5f, false, damagable, owner);
				if (character != null) {
					character.addBurnTime(owner, Gadoken.defaultObj, 1f);
				}
				break;
			case (int)ProjIds.Raijingeki:
				damagerMessage = onStunShotDamage(1.25f, false, damagable, owner);
				break;
			case (int)ProjIds.Raijingeki2:
				damagerMessage = onStunShotDamage(0.75f, false, damagable, owner);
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
			if (projId == 26 && weakness) //crystal hunter
			{
				damage = 4f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == 39 && weakness) //strike chain
			{
				damage *= 2f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == 17 && weakness) //tornado
			{
				damage = 1.5f;
				weakness = true;
				flinch = 26;
			}
			if (projId == 47 && weakness) //acid burst
			{
				damage = 4f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 65 && weakness) //gravity W
			{
				damage = 3f;
				weakness = true;
				flinch = 26;
			}
			if (projId == 40 && weakness) // magnet mine
			{
				damage = 6f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 67 && weakness) //frost shield
			{
				damage = 5f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 69 && weakness) //frost shield charged
			{
				damage = 5f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 68 && weakness) //frost shield proj air
			{
				damage = 5f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 62 && weakness) //raysplasher charged
			{
				damage = 3f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 61 && weakness) //raysplasher 
			{
				damage = 3f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 29 && weakness) //bubbles charged
			{
				damage = 3f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 36 && weakness) //sonic slicer 
			{
				damage = 3f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 51 && weakness) //ParasiticBombProj best buff tbh
			{
				damage = 4f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 54 && weakness) //TriadThunderProj
			{
				damage = 4f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 24 && weakness) //shotgun ice sled..
			{
				damage *= 3f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 25 && weakness) //shotgun ice proj charged
			{
				flinch = 0;
				damage = 2f;
				weakness = false;
			}
			if (projId == 13 && weakness) //rolling shield charged
			{
				damage = 4f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 22 && weakness) //b.charged 
			{
				damage = 4f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 70 && weakness) //tfang uncharged
			{
				damage = 2f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 72 && weakness) //tfang charged
			{
				damage = 3f;
				weakness = false;
				flinch = 26;
			}

			if (projId == 306 && character != null && character.isCrystalized)
			{
				damage *= 2f;
			}

			if (character != null && damage > 0 && damagable != owner) {
				if (projId == (int)ProjIds.Shoryuken || projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.625m);
				}
				if (projId == (int)ProjIds.Shoryuken || projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.4375m);
				}

				if (character.scannerDamageStacks > 0) {
					character.scannerDamageStacks -= 1;
					damage += 1;
				}
				if (!character.sprite.name.StartsWith("sigma_head")) {
					character.subTankCooldown = Character.subTankCooldownMax;
				}
			}
			if (maverick != null && damage > 0 && damagable != owner) {
				if (projId == (int)ProjIds.Shoryuken || projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.625m);
				}
				if (projId == (int)ProjIds.Shoryuken || projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.4375m);
				}

				if (maverick.scannerDamageStacks > 0) {
					maverick.scannerDamageStacks -= 1;
					damage += 1;
				}
				maverick.subTankCooldown = Maverick.subTankCooldownMax;
			}
			if (rideArmor != null && damage > 0 && damagable != owner) {
				if (projId == (int)ProjIds.Shoryuken || projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.625m);
				}
				if (projId == (int)ProjIds.Shoryuken || projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.4375m);
				}

				if (rideArmor.scannerDamageStacks > 0) {
					rideArmor.scannerDamageStacks -= 1;
					damage += 1;
				}
				rideArmor.subTankCooldown = RideArmor.subTankCooldownMax;
			}
		}
		bool spiked = false;
		bool playHurtSound = false;
		if (character != null)
		{
			if ((damagingActor as Projectile)?.flinchOnGuard == false && character.sprite.name.Contains("block")) {
				flinch = 0;
			}

			bool isStompWeapon = (weaponKillFeedIndex == 19 || weaponKillFeedIndex == 58 || weaponKillFeedIndex == 51 || weaponKillFeedIndex == 59 || weaponKillFeedIndex == 60) && projId != 144;
			if (projId == 248)
			{
				isStompWeapon = true;
			}
			if (projId == 121 || projId == 228 || projId == 283)
			{
				isStompWeapon = true;
			}
			if (projId == (int)NewProjIds.RideStomp
				|| projId == (int)NewProjIds.GatorStomp
			) {
				isStompWeapon = true;
			}
			if (isStompWeapon)
			{
				character.flattenedTime = 0.5f;
			}
			if (character.charState is SwordBlock)
			{
				weakness = false;
			}
			if (character.sprite.name.Contains("_ra_") && (projId == 179 || projId == 180))
			{
				damage *= 1.5f;
				playHurtSound = true;
			}
			if (character.ownedByLocalPlayer && character.charState.superArmor && projId != 201)
			{
				flinch = 0;
			}
			switch (projId)
			{
			case 14:
				character.addBurnTime(owner, new FireWave(), 0.5f);
				break;
			case 16:
				character.addBurnTime(owner, new FireWave(), 2f);
				break;
			case 42:
				character.addBurnTime(owner, new SpeedBurner(null), 0.5f);
				break;
			case 45:
				if (character != owner.character)
				{
					character.addBurnTime(owner, new SpeedBurner(null), 0.5f);
				}
				break;
			case 162:
			case 163:
				character.addBurnTime(owner, new Napalm(NapalmType.FireGrenade), 1f, 1);
				break;
			case 164:
				character.addBurnTime(owner, new Napalm(NapalmType.FireGrenade), 0.5f);
				break;
			case 95:
				character.addBurnTime(owner, new RyuenjinWeapon(owner), 2f);
				break;
			case 210:
				character.addBurnTime(owner, new FlameBurner(0), 0.25f, 4);
				break;
			case 212:
				character.addBurnTime(owner, new FlameBurner(0), 0.25f, 6);
				break;
			case 214:
				character.addBurnTime(owner, new FlameBurner(0), 2f, 6);
				break;
			case 103:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 1f);
				break;
			case 104:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 1f);
				break;
			case 247:
				character.addBurnTime(owner, new FlameMFireballWeapon(), 1f);
				break;
			case 252:
				character.addBurnTime(owner, new FlameMOilFireWeapon(), 8f);
				break;
			case 253:
				character.addBurnTime(owner, new VelGFireWeapon(), 0.5f);
				break;
			case 218:
				character.addBurnTime(owner, new WolfSigmaHeadWeapon(), 3f);
				break;
			case 172:
				character.addBurnTime(owner, new VileFlamethrower(VileFlamethrowerType.WildHorseKick), 0.5f);
				break;
			case 292:
				character.addBurnTime(owner, FlameStag.getWeapon(), 1f);
				break;
			case 290:
				character.addBurnTime(owner, FlameStag.getUppercutWeapon(null), 2f);
				break;
			}
			switch (projId)
			{
			case 206:
				character.addIgFreezeProgress(0.35f, 2, 0.25f);
				break;
			case 207:
				character.addIgFreezeProgress(2f, 2);
				break;
			case 208:
				character.addIgFreezeProgress(0.117f, 2);
				break;
			case 100:
				character.addIgFreezeProgress(3f, 2);
				break;
			case 101:
				if (character.freezeInvulnTime <= 0f && character.charState is not Frozen
					&& !character.isCCImmuneHyperMode() && !character.isInvulnerable()
				) {
					flinch = 0;
					character.freeze(2);
				}
				break;
			case 254:
				character.addIgFreezeProgress(2f, 2, 0.5f);
				break;
			case 201:
				character.barrierCooldown = 3f;
				character.barrierTime = 0f;
				break;
			case 25:
				character.addIgFreezeProgress(4f, 5);
				break;
			case 223:
				character.addIgFreezeProgress(4f, 2);
				break;
			case 117:
				character.addIgFreezeProgress(1.5f, 2);
				break;
			case 118:
				character.addIgFreezeProgress(4f, 2);
				break;
			case 173:
				character.addIgFreezeProgress(1f, 2);
				break;
			case 190:
				if (damagingActor != null)
				{
					character.splashLaserKnockback(damagingActor.deltaPos);
				}
				break;
			case 122:
			case 144:
			case 249:
				if (character.grounded)
				{
					character.changeState(new KnockedDown((!(character.pos.x < damagingActor?.pos.x)) ? 1 : (-1)), forceChange: true);
				}
				break;
			case 143:
				if (!character.grounded)
				{
					character.vel.y += 300f;
					spiked = true;
				}
				break;
			case (int)NewProjIds.SnowRiderProj:
				character.addIgFreezeProgress(1.75f, 4);
				break;
			default:
				if (weaponIndex == 7 || weaponIndex == 154)
				{
					if (character.player.isX)
					{
						character.stingChargeTime = 0f;
					}
				}
				else if (projId == 250)
				{
					character.addOilTime(owner, 8f);
					character.playSound("flamemOil");
				}
				break;
			}
			if (character.player.isX && character.checkMaverickWeakness((ProjIds)projId))
			{
				weakness = true;
				flinch = 26;
				if (damage == 0f)
				{
					damage = 4f;
				}
			}
			if (projectileFlinchCooldowns.ContainsKey(projId))
			{
				int flinchKey2 = getFlinchKeyFromProjId(projId);
				if (!character.flinchCooldown.ContainsKey(flinchKey2))
				{
					character.flinchCooldown[flinchKey2] = 0f;
				}
				if (character.flinchCooldown[flinchKey2] > 0f)
				{
					flinch = 0;
				}
				else
				{
					character.flinchCooldown[flinchKey2] = projectileFlinchCooldowns[projId];
				}
			}
			if (character.isVileMK2 && damage > 0f && !isArmorPiercing(projId) && hitFromBehind(character, damagingActor, owner))
			{
				damage -= 1f;
				if (damage < 1f)
				{
					damage = 0f;
					character.playSound("ding");
				}
			}
			if (damage > 0f)
			{
				bool isShotgunIceAndFrozen = character.sprite.name.Contains("frozen") && weaponKillFeedIndex == 8;
				if ((flinch > 0 || weakness) && !isShotgunIceAndFrozen)
				{
					float miniFlinchTime = 0f;
					if (getIsMiniFlinch(projId))
					{
						miniFlinchTime = 0.1f;
						victim?.playSound("hit");
					}
					else
					{
						victim?.playSound("hurt");
					}
					if (flinch == 0)
					{
						flinch = 26;
					}
					int hurtDir2 = -character.xDir;
					if (damagingActor != null)
					{
						hurtDir2 = ((!(damagingActor.pos.x > character.pos.x)) ? 1 : (-1));
					}
					if (projId == 66)
					{
						hurtDir2 = 0;
					}
					character.setHurt(hurtDir2, flinch, miniFlinchTime, spiked);
					if (weaponKillFeedIndex != 18)
					{
					}
				}
				else if (playHurtSound || weaponKillFeedIndex == 18 || (projId == 192 && damage > 1f) || ((projId == 194 || projId == 195) && damage > 2f) || ((projId == 182 || projId == 183) && damage > 8f))
				{
					victim?.playSound("hurt");
				}
				else
				{
					victim?.playSound("hit");
				}
			}
		}
		else if (rideArmor != null)
		{
			float rideFlinch = flinch;
			if (projId == 177) {
				rideFlinch = 26;
				damage *= 2f;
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
			if (damage > 0f)
			{
				victim.playSound("hurt");
			}
		}
		else if (maverick != null)
		{
			if (projId == 177)// || projId == 180)
			{
				damage *= 2f;
			}
			if (maverick.player.isTagTeam() && !maverick.state.superArmor)
			{
				if (flinch < 13)
				{
					flinch = 0;
				}
				if (maverick is FlameMammoth || maverick is SparkMandrill || maverick is WheelGator)
				{
					flinch = 0;
				}
				else if (!(maverick is ChillPenguin) && !(maverick is Velguarder) && !(maverick is MorphMothCocoon) && !(maverick is BubbleCrab) && !(maverick is CrystalSnail))
				{
					flinch = ((flinch == 26) ? 13 : flinch);
				}
			}
			else
			{
				flinch = 0;
			}
			bool isOnFlinchCooldown = false;
			float flinchCooldownTime = (projectileFlinchCooldowns.ContainsKey(projId) ? projectileFlinchCooldowns[projId] : 0.75f);
			int flinchKey = getFlinchKeyFromProjId(projId);
			if (!maverick.flinchCooldown.ContainsKey(flinchKey))
			{
				maverick.flinchCooldown[flinchKey] = 0f;
			}
			if (maverick.flinchCooldown[flinchKey] > 0f)
			{
				isOnFlinchCooldown = true;
			}
			else
			{
				maverick.flinchCooldown[flinchKey] = flinchCooldownTime;
			}
			weakness = maverick.checkWeakness((WeaponIds)weaponIndex, (ProjIds)projId, out var newState);
			if (weakness && (projId == 26 || projId == 307))
			{
				damage = 2f;
			}
			if (newState != null && !isOnFlinchCooldown)
			{
				maverick.changeState(newState, ignoreCooldown: true);
			}
			if (weakness)
			{
				flinch = 26;
			}
			else
			{
				if (maverick is ArmoredArmadillo aa && (hitFromBehind(maverick, damagingActor, owner) || maverick.sprite.name == "armoreda_roll") && !aa.hasNoArmor() && !isArmorPiercingOrElectric(projId))
				{
					damage = MathF.Floor(damage * 0.5f);
					if (damage == 0f)
					{
						maverick.playSound("ding");
					}
				}
				if (maverick.sprite.name == "armoreda_block" && damage > 0f && !isArmorPiercingOrElectric(projId) && isArmoredAGuardBlocking(maverick, damagingActor, owner))
				{
					if (maverick.ownedByLocalPlayer && damage > 2f && damagingActor is Projectile proj && proj.shouldVortexSuck && proj.destroyOnHit)
					{
						maverick.changeState(new ArmoredAGuardChargeState(damage * 2f));
					}
					flinch = 0;
					damage = 0f;
					maverick.playSound("ding");
					if (owner.isZero && owner.character != null && owner.ownedByLocalPlayer && !owner.character.isHyperZero() && (projId == 84 || projId == 85 || projId == 86 || projId == 87))
					{
						owner.character.changeState(new ZeroClang(-owner.character.xDir));
					}
				}
			}
			if (damage > 0f)
			{
				if (flinch > 0 && !isOnFlinchCooldown)
				{
					victim.playSound("weakness");
					if (newState == null)
					{
						int hurtDir = -maverick.xDir;
						if (damagingActor != null)
						{
							hurtDir = ((!(damagingActor.pos.x > maverick.pos.x)) ? 1 : (-1));
						}
						maverick.changeState(new MHurt(hurtDir, flinch), ignoreCooldown: true);
					}
				}
				else
				{
					victim.playSound("hit");
				}
			}
		}
		else if (damage > 0f)
		{
			victim?.playSound("hit");
		}
		if (damage > 0f)
		{
			victim.addRenderEffect(RenderEffectType.Hit, 0.05f, 0.1f);
		}
		float finalDamage = damage * (float)((!weakness) ? 1 : 2) * owner.getDamageModifier();
		damagable.applyDamage(owner, weaponKillFeedIndex, finalDamage, projId);
		return true;
	}

	private static bool getIsMiniFlinch(int projId)
	{
		if (projId != 19 && projId != 55 && projId != 56 && projId != 54 && projId != 156 && projId != 188 && projId != 189 && projId != 202 && projId != 203 && projId != 204 && projId != 205)
		{
			return projId == 256;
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
		if (projId == (int)NewProjIds.SelfDmg
			|| projId == (int)ProjIds.SpiralMagnum //194
			|| projId == (int)ProjIds.AssassinBullet //182
			|| projId == (int)ProjIds.AssassinBulletQuick //183
			|| projId == (int)ProjIds.VileMK2Grab //165
			|| projId == (int)ProjIds.UPGrab //80
			|| projId == (int)ProjIds.LaunchODrain //236
			|| projId == (int)ProjIds.DistanceNeedler //136
			|| projId == (int)ProjIds.Raijingeki //98
			|| projId == (int)ProjIds.Raijingeki2 //99
			|| projId == (int)ProjIds.CFlasher //109
			|| projId == (int)ProjIds.SpeedBurnerCharged //50
			|| projId == (int)ProjIds.MetteurCrash //176
		) {
			return true;
		}
		return false;
	}

	public static bool isElectric(int? projId)
	{
		if (projId != 19 && projId != 20 && projId != 54 && projId != 55 && projId != 56 && projId != 57 && projId != 98 && projId != 99 && projId != 96 && projId != 156 && projId != 201 && projId != 202 && projId != 203 && projId != 204 && projId != 205 && projId != 229 && projId != 221 && projId != 256 && projId != 257)
		{
			return projId == 275;
		}
		return true;
	}

	private static int getFlinchKeyFromProjId(int projId)
	{
		if (projId == 54 || projId == 55 || projId == 56)
		{
			projId = 54;
		}
		return 1000 + projId;
	}

	private static bool hitFromBehind(Actor actor, Actor proj, Player projOwner)
	{
		if (proj != null && proj is Projectile && proj.deltaPos.x != 0f)
		{
			if (actor.xDir == -1 && proj.deltaPos.x < 0f)
			{
				return true;
			}
			if (actor.xDir == 1 && proj.deltaPos.x > 0f)
			{
				return true;
			}
			return false;
		}
		if (projOwner.character == null)
		{
			return false;
		}
		Point damagePos = projOwner.character.pos;
		if (!(actor.pos.x < damagePos.x) || actor.xDir != -1)
		{
			if (actor.pos.x > damagePos.x)
			{
				return actor.xDir == 1;
			}
			return false;
		}
		return true;
	}

	private static bool isArmoredAGuardBlocking(Maverick aa, Actor proj, Player projOwner)
	{
		if (proj != null && proj is Projectile && proj.deltaPos.x != 0f)
		{
			if (aa.xDir == 1 && proj.deltaPos.x < 0f)
			{
				return true;
			}
			if (aa.xDir == -1 && proj.deltaPos.x > 0f)
			{
				return true;
			}
			return false;
		}
		if (projOwner?.character == null)
		{
			return false;
		}
		Point damagePos = projOwner.character.pos;
		if (!(aa.pos.x < damagePos.x) || aa.xDir != 1)
		{
			if (aa.pos.x > damagePos.x)
			{
				return aa.xDir == -1;
			}
			return false;
		}
		return true;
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
		(damagable as Character)?.addAcidTime(attacker, acidTime);
		return null;
	}

	public static bool unassistable(int? projId)
	{
		if (projId != (int)ProjIds.Burn //317
			&& projId != (int)ProjIds.Tornado //17
			&& projId != (int)ProjIds.VoltTornado // 204
			&& projId != (int)ProjIds.VoltTornadoHyper // 205
			&& projId != (int)ProjIds.FlameBurner // 210
			&& projId != (int)ProjIds.FlameBurner2 // 211
			&& projId != (int)ProjIds.FlameBurnerHyper // 212
			&& projId != (int)ProjIds.BoomerangCharged // 22
			&& projId != (int)ProjIds.Napalm2Flame // 164
			//&& projId != (int)ProjIds.Napalm2Wall // 163
			&& projId != (int)ProjIds.TunnelFang // 70
			&& projId != (int)ProjIds.TunnelFang2 // 71
			&& projId != (int)ProjIds.GravityWell // 65
			&& projId != (int)ProjIds.SpinWheel // 33
			&& projId != (int)ProjIds.AwakenedAura //115
		) {
			return false;
		}
		return true;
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
			14 => true, 
			16 => true, 
			42 => true, 
			45 => true, 
			162 => true, 
			164 => true, 
			95 => true, 
			210 => true, 
			212 => true, 
			214 => true, 
			103 => true, 
			104 => true, 
			247 => true, 
			252 => true, 
			253 => true, 
			218 => true, 
			172 => true, 
			_ => false, 
		};
	}

	public static bool isBoomerang(int? projId)
	{
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 21 && projId != 22)
		{
			return projId == 237;
		}
		return true;
	}

	public static bool isSonicSlicer(int? projId)
	{
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 36 && projId != 38 && projId != 37 && projId != 310)
		{
			return projId == 311;
		}
		return true;
	}

	public static (int, float) getMultiHitNum(int projId) {
		if (projId == (int)NewProjIds.ZSaberSpin) {
			return (2, 0.066f);
		} else if (projId == (int)ProjIds.EBlade) {
			return (3, 0.05f);
		} else if (projId == (int)ProjIds.Raijingeki) {
			return (3, 0.1f);
		} else if (projId == (int)ProjIds.Raijingeki2) {
			return (2, 0.1f);
		} 
		return (1, 10);
	}
}
