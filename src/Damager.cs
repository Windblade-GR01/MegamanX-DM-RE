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

	public const float ohkoDamage = 500f;

	public const float headshotModifier = 2f;

	public static readonly Dictionary<int, float> projectileFlinchCooldowns = new Dictionary<int, float>
	{
		{ 20, 1f },
		{ 55, 2.25f },
		{ 56, 2.25f },
		{ 57, 2.25f },
		{ 220, 1f },
		{ 222, 1f },
		{ 19, 1f },
		{ 136, 1f },
		{ 138, 1f },
		{ 137, 1f },
		{ 155, 1f },
		{ 156, 1f },
		{ 157, 1f },
		{ 158, 1f },
		{ 159, 1f },
		{ 165, 1f },
		{ 75, 1f },
		{ 83, 1f },
		{ 152, 1f },
		{ 154, 1f },
		{ 153, 1f },
		{ 61, 1f },
		{ 126, 1f },
		{ 42, 1f },
		{ 282, 1f },
		{ 286, 0.9f },
		{ 290, 1f },
		{ 315, 1f },
		{ 302, 1f },
		{ 46, 0.5f },
		{ 273, 1f },
		{ 327, 1f },
		{ 295, 1f },
		{ 389, 1f },
		{ 388, 1f },
		{ 85, 1f },
		{ 199, 1f },
		{ 365, 1f },
		{ 366, 1f }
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
		if (projId == 67)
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
			else if (owner.character.isNightshadeZero()) { newFlinch = 36; }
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
		if (projId == 59 && victim.ownedByLocalPlayer && isVictimImmuneToQuake(victim))
		{
			return false;
		}
		Character character2 = owner.character;
		if (character2 != null && character2.isDarkHoldBS.getValue())
		{
			return false;
		}
		string key = projId + "_" + owner.id;
		if (projId == 110)
		{
			key = 109 + "_" + owner.id;
		}
		if (projId == 203)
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
		if (damagable != null && !(damagable is CrackedWall) && owner != null && owner.isMainPlayer && !isDot(projId))
		{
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
				damagerMessage = onCrystalDamage(damagable, owner, 2);
				break;
			case 325:
				damagerMessage = onCrystalDamage(damagable, owner, 2);
				break;
			case 48:
				damagerMessage = onAcidDamage(damagable, owner, 2f);
				break;
			case 49:
				damagerMessage = onAcidDamage(damagable, owner, 1f);
				break;
			case 50:
				damagerMessage = onAcidDamage(damagable, owner, 3f);
				break;
			case 341:
				damagerMessage = onAcidDamage(damagable, owner, 2f);
				break;
			case 342:
				damagerMessage = onAcidDamage(damagable, owner, 2f);
				break;
			case 343:
				damagerMessage = onAcidDamage(damagable, owner, 1f);
				break;
			case 344:
				damagerMessage = onAcidDamage(damagable, owner, 2f);
				break;
			case 52:
				damagerMessage = onParasiticBombDamage(damagable, owner);
				break;
			case 144:
			case 145:
			case 314:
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
				damagerMessage = onStunShotDamage(1f, false, damagable, owner);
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
			if (projId == 27 && weakness)
			{
				damage = 4f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == 40 && weakness)
			{
				damage *= 2f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == 18 && weakness)
			{
				damage = 1.5f;
				weakness = true;
				flinch = 26;
			}
			if (projId == 48 && weakness)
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
			if (projId == 66 && weakness)
			{
				damage = 2f;
				weakness = false;
				flinch = 26;
			}
			if (projId == 324 && character != null && character.isCrystalized)
			{
				damage *= 2f;
			}

			if (character != null && damage > 0 && damagable != owner) {
				if (projId == (int)ProjIds.Shoryuken) {
					damage = (float)Math.Floor((decimal)character.player.maxHealth * 0.625m);
				}
				if (projId == (int)ProjIds.Hadouken) {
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
				if (projId == (int)ProjIds.Shoryuken) {
					damage = (float)Math.Floor((decimal)maverick.maxHealth * 0.625m);
				}
				if (projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)maverick.maxHealth * 0.4375m);
				}

				if (maverick.scannerDamageStacks > 0) {
					maverick.scannerDamageStacks -= 1;
					damage += 1;
				}
				maverick.subTankCooldown = Maverick.subTankCooldownMax;
			}
			if (rideArmor != null && damage > 0 && damagable != owner) {
				if (projId == (int)ProjIds.Shoryuken) {
					damage = (float)Math.Floor((decimal)rideArmor.maxHealth * 0.625m);
				}
				if (projId == (int)ProjIds.Hadouken) {
					damage = (float)Math.Floor((decimal)rideArmor.maxHealth * 0.4375m);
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

			bool isStompWeapon = (weaponKillFeedIndex == 19 || weaponKillFeedIndex == 58 || weaponKillFeedIndex == 51 || weaponKillFeedIndex == 59 || weaponKillFeedIndex == 60) && projId != 161;
			if (projId == 266 || projId == 133 || projId == 246 || projId == 301 || projId == 373 || projId == 349 || projId == 389 || projId == 340)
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
			if (character.isAlwaysHeadshot() && (projId == 197 || projId == 198))
			{
				damage *= 1.5f;
				playHurtSound = true;
			}
			if (character.ownedByLocalPlayer && character.charState.superArmor && projId != 219)
			{
				flinch = 0;
			}
			switch (projId)
			{
			case 15:
				character.addBurnTime(owner, new FireWave(), 0.5f);
				break;
			case 17:
				character.addBurnTime(owner, new FireWave(), 2f);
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
			case 181:
				character.addBurnTime(owner, new Napalm(NapalmType.FireGrenade), 0.5f);
				break;
			case 104:
				character.addBurnTime(owner, new RyuenjinWeapon(owner), 2f);
				break;
			case 228:
				character.addBurnTime(owner, new FlameBurner(0), 0.5f, 4);
				break;
			case 230:
				character.addBurnTime(owner, new FlameBurner(0), 2f, 6);
				break;
			case 232:
				character.addBurnTime(owner, new FlameBurner(0), 2f, 6);
				break;
			case 112:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 0.5f);
				break;
			case 113:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 0.5f);
				break;
			case 265:
				character.addBurnTime(owner, new FlameMFireballWeapon(), 1f);
				break;
			case 270:
				character.addBurnTime(owner, new FlameMOilFireWeapon(), 8f);
				break;
			case 271:
				character.addBurnTime(owner, new VelGFireWeapon(), 0.5f);
				break;
			case 236:
				character.addBurnTime(owner, new WolfSigmaHeadWeapon(), 3f);
				break;
			case 190:
				character.addBurnTime(owner, new VileFlamethrower(VileFlamethrowerType.WildHorseKick), 0.5f);
				break;
			case 310:
				character.addBurnTime(owner, FlameStag.getWeapon(), 1f);
				break;
			case 308:
				character.addBurnTime(owner, FlameStag.getUppercutWeapon(null), 2f);
				break;
			case 380:
				character.addBurnTime(owner, new Weapon(WeaponIds.DrDopplerGeneric, 156), 1f);
				break;
			case 385:
				character.addBurnTime(owner, new Sigma3FireWeapon(), 0.5f);
				break;
			}
			switch (projId)
			{
			case 224:
				character.addIgFreezeProgress(0.35f, 2, 0.25f);
				break;
			case 225:
				character.addIgFreezeProgress(2f, 2);
				break;
			case 226:
				character.addIgFreezeProgress(0.117f, 2, 0.25f);
				break;
			case 109:
				character.addIgFreezeProgress(3f, 2);
				break;
			case 110:
				if (character.freezeInvulnTime <= 0f && character.charState is not Frozen
					&& !character.isCCImmuneHyperMode() && !character.isInvulnerable()
				) {
					character.freeze(2);
					flinch = 0;
				}
				break;
			case 272:
				character.addIgFreezeProgress(2f, 2, 0.5f);
				break;
			case 337:
				character.freeze(2);
				break;
			case 219:
				character.barrierCooldown = 3f;
				character.barrierTime = 0f;
				break;
			case 26:
				character.addIgFreezeProgress(4f, 5);
				break;
			case 241:
				character.addIgFreezeProgress(4f, 2);
				break;
			case 129:
				character.addIgFreezeProgress(1.5f, 2);
				break;
			case 130:
				character.addIgFreezeProgress(4f, 2);
				break;
			case 191:
				character.addIgFreezeProgress(1f, 2);
				break;
			case 208:
				if (damagingActor != null)
				{
					character.splashLaserKnockback(damagingActor.deltaPos);
				}
				break;
			case 134:
			case 161:
			case 267:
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
				character.addIgFreezeProgress(1.75f, 4);
				break;
			default:
				if (weaponIndex == 7 || weaponIndex == 161)
				{
					if (character.player.isX)
					{
						character.stingChargeTime = 0f;
					}
					break;
				}
				switch (projId)
				{
				case 268:
					character.addOilTime(owner, 8f);
					character.playSound("flamemOil");
					break;
				case 396:
					character.addDarkHoldTime(owner, 4f);
					break;
				case 323:
					character.addInfectedTime(owner, 4f);
					break;
				}
				break;
			}
			if (owner != null && owner.character?.isNightmareZeroBS.getValue() == true)
			{
				character.addInfectedTime(owner, damage);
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
			float flinchCooldown = 0f;
			if (projectileFlinchCooldowns.ContainsKey(projId))
			{
				flinchCooldown = projectileFlinchCooldowns[projId];
			}
			if (owner.character != null && owner.character.isBlackZero() && projId != 391)
			{
				if (flinch >= 13)
				{
					flinch = 26;
				}
				else
				{
					flinch = 13;
					flinchCooldown = 1f;
				}
				damage = MathF.Ceiling(damage * 1.5f);
			}
			if (flinchCooldown > 0f)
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
					character.flinchCooldown[flinchKey2] = flinchCooldown;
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
					if (projId == 67)
					{
						hurtDir2 = 0;
					}
					character.setHurt(hurtDir2, flinch, miniFlinchTime, spiked);
					if (weaponKillFeedIndex != 18)
					{
					}
				}
				else if (playHurtSound || weaponKillFeedIndex == 18 || (projId == 210 && damage > 1f) || ((projId == 212 || projId == 213) && damage > 2f) || ((projId == 200 || projId == 201) && damage > 8f))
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
			if (projId == (int)ProjIds.BeastKiller) {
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
				rideArmor.playHurtAnim();
			}
			if (damage > 0f)
			{
				victim.playSound("hurt");
			}
		}
		else if (maverick != null)
		{
			if (projId == (int)ProjIds.BeastKiller))
			{
				damage *= 2f;
			}
			if (maverick.player.isTagTeam() && !maverick.state.superArmor)
			{
				if (flinch < 13)
				{
					flinch = 0;
				}
				if (maverick.isHeavy)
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
			weakness = maverick.checkWeakness((WeaponIds)weaponIndex, (ProjIds)projId, out var newState, owner?.isSigma ?? true);
			if (weakness && (projId == 27 || projId == 325))
			{
				damage = 2f;
			}
			if (weakness && (projId == 48 || projId == 341 || projId == 342))
			{
				damage = 1f;
			}
			if (weakness && projId == 52)
			{
				damage = 2f;
			}
			if (newState != null && !isOnFlinchCooldown && maverick.ownedByLocalPlayer)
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
					if (owner.isZero && owner.character != null && owner.ownedByLocalPlayer && !owner.character.isHyperZero() && (projId == 92 || projId == 93 || projId == 94 || projId == 95))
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
						if (maverick.ownedByLocalPlayer)
						{
							maverick.changeState(new MHurt(hurtDir, flinch), ignoreCooldown: true);
						}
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
		if (damage > 0f && (character == null || !character.isDarkHoldBS.getValue()))
		{
			victim.addRenderEffect(RenderEffectType.Hit, 0.05f, 0.1f);
		}
		float finalDamage = damage * (float)((!weakness) ? 1 : 2) * owner.getDamageModifier();
		if (finalDamage > 0f && character != null && character.ownedByLocalPlayer && character.charState is XUPParryStartState parryState && parryState.canParry() && !isDot(projId))
		{
			parryState.counterAttack(owner, damagingActor, Math.Max(finalDamage * 2f, 4f));
			return true;
		}
		if (finalDamage > 0f && character != null && character.ownedByLocalPlayer && character.charState is KKnuckleParryStartState parryState2 && parryState2.canParry() && !isDot(projId))
		{
			parryState2.counterAttack(owner, damagingActor, 4f);
			return true;
		}
		damagable.applyDamage(owner, weaponKillFeedIndex, finalDamage, projId);
		return true;
	}

	private static bool getIsMiniFlinch(int projId)
	{
		if (projId != 20 && projId != 56 && projId != 57 && projId != 55 && projId != 173 && projId != 206 && projId != 207 && projId != 220 && projId != 221 && projId != 222 && projId != 223 && projId != 274 && projId != 351 && projId != 378)
		{
			return projId == 199;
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
		if (projId != 212 && projId != 200 && projId != 201 && projId != 182 && projId != 84 && projId != 254 && projId != 150 && projId != 107 && projId != 108 && projId != 118 && projId != 51)
		{
			return projId == 194;
		}
		return true;
	}

	public static bool isDot(int? projId)
	{
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 51)
		{
			return projId == 391;
		}
		return false;
	}

	public static bool isElectric(int? projId)
	{
		if (projId != 20 && projId != 21 && projId != 55 && projId != 56 && projId != 57 && projId != 58 && projId != 107 && projId != 108 && projId != 105 && projId != 173 && projId != 219 && projId != 220 && projId != 221 && projId != 222 && projId != 223 && projId != 247 && projId != 239 && projId != 274 && projId != 275)
		{
			return projId == 293;
		}
		return true;
	}

	private static int getFlinchKeyFromProjId(int projId)
	{
		if (projId == 55 || projId == 56 || projId == 57)
		{
			projId = 55;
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
		if (projId != 391 && projId != 18 && projId != 222 && projId != 223 && projId != 228 && projId != 229 && projId != 230 && projId != 23 && projId != 181 && projId != 180 && projId != 73 && projId != 74 && projId != 66 && projId != 34 && projId != 150 && projId != 55)
		{
			return projId == 57;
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
			15 => true, 
			17 => true, 
			43 => true, 
			46 => true, 
			179 => true, 
			181 => true, 
			104 => true, 
			228 => true, 
			230 => true, 
			232 => true, 
			112 => true, 
			113 => true, 
			265 => true, 
			270 => true, 
			271 => true, 
			236 => true, 
			190 => true, 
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
			return projId == 255;
		}
		return true;
	}

	public static bool isSonicSlicer(int? projId)
	{
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 37 && projId != 39 && projId != 38 && projId != 328)
		{
			return projId == 329;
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
