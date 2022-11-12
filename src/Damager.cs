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

	public static readonly Dictionary<int, float> weaponFlinchCooldowns = new Dictionary<int, float>
	{
		{ 18, 1f },
		{ 57, 1f },
		{ 49, 1f },
		{ 47, 1f },
		{ 51, 1f },
		{ 59, 1f },
		{ 64, 1f },
		{ 77, 1f },
		{ 43, 1f },
		{ 85, 1f },
		{ 26, 1f }
	};

	public static readonly Dictionary<int, float> projectileFlinchCooldowns = new Dictionary<int, float>
	{
		{ 19, 1f },
		{ 54, 2.25f },
		{ 55, 2.25f },
		{ 56, 2.25f },
		{ 201, 1f },
		{ 203, 1f },
		{ 18, 1f },
		{ 122, 1f },
		{ 123, 1f },
		{ 125, 1f },
		{ 124, 1f }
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
		if (projId == 65)
		{
			return false;
		}
		float newDamage = (overrideDamage.HasValue ? overrideDamage.Value : damage);
		int newFlinch = (overrideFlinch.HasValue ? overrideFlinch.Value : flinch);
		if (owner.character != null && owner.character.isBlackZero())
		{
			if (!Global.level.isHyperDM() || owner.character.isEigengrauZero()) {
				if (newFlinch < 26) { newFlinch = 26; }
			} else {
				if (newFlinch < 2) { newFlinch = 2; }
			}
			newDamage = MathF.Ceiling(newDamage * 1.5f);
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
		string key = projId + "_" + owner.id;
		if (projId == 100)
		{
			key = 99 + "_" + owner.id;
		}
		if (projId == 184)
		{
			key = key + "_" + damagingActor?.netId;
		}
		IDamagable damagable = victim as IDamagable;
		Character character = victim as Character;
		RideArmor rideArmor = victim as RideArmor;
		Maverick maverick = victim as Maverick;
		if (damagable == null)
		{
			return false;
		}
		if (!damagable.projectileCooldown.ContainsKey(key))
		{
			damagable.projectileCooldown[key] = 0f;
		}
		if (damagable.projectileCooldown[key] != 0f)
		{
			return false;
		}
		damagable.projectileCooldown[key] = hitCooldown;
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
		if (damagable.isInvincible(owner, projId))
		{
			victim.playSound("ding");
			return true;
		}
		if (!damagable.canBeDamaged(owner.alliance, owner.id, projId))
		{
			return true;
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
				damagerMessage = onCrystalDamage(damagable, owner);
				break;
			case 47:
				damagerMessage = onAcidDamage(damagable, owner, 2f);
				break;
			case 48:
				damagerMessage = onAcidDamage(damagable, owner, 1f);
				break;
			case 49:
				damagerMessage = onAcidDamage(damagable, owner, 3f);
				break;
			case 51:
				damagerMessage = onParasiticBombDamage(damagable, owner);
				break;
			case 129:
			case 130:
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
				damagerMessage = onStunShotDamage(damagable, owner);
				break;
			case (int)NewProjIds.GadokenOverclock:
				damagerMessage = onStunShotDamage(damagable, owner);
				character.addBurnTime(owner, Gadoken.defaultObj, 1f);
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
			if (projId == 26 && weakness)
			{
				damage = 4f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == 39 && weakness)
			{
				damage *= 2f;
				weakness = false;
				flinch = 0;
				victim?.playSound("hurt");
			}
			if (projId == 17 && weakness)
			{
				damage = 1f;
				weakness = true;
				flinch = 26;
			}
			if (projId == 47 && weakness)
			{
				damage = 1f;
				weakness = true;
				flinch = 26;
			}
			if (projId == 64 && weakness)
			{
				damage = 2f;
				weakness = true;
				flinch = 26;
			}

			if (character != null && damage > 0 && damagable != owner) {
				if (character.scannerDamageStacks > 0) {
					character.scannerDamageStacks -= 1;
					damage += 1;
				}
				character.subTankCooldown = Character.subTankCooldownMax;
			}
			if (maverick != null && damage > 0 && damagable != owner) {
				if (maverick.scannerDamageStacks > 0) {
					maverick.scannerDamageStacks -= 1;
					damage += 1;
				}
				maverick.subTankCooldown = Maverick.subTankCooldownMax;
			}
			if (rideArmor != null && damage > 0 && damagable != owner) {
				if (rideArmor.scannerDamageStacks > 0) {
					rideArmor.scannerDamageStacks -= 1;
					damage += 1;
				}
				rideArmor.subTankCooldown = RideArmor.subTankCooldownMax;
			}
		}
		bool spiked = false;
		if (character != null)
		{
			bool isStompWeapon = (weaponKillFeedIndex == 19 || weaponKillFeedIndex == 58 || weaponKillFeedIndex == 51 || weaponKillFeedIndex == 59 || weaponKillFeedIndex == 60) && projId != 143;
			if (projId == 247 && damage > 2f)
			{
				isStompWeapon = true;
			}
			if (projId == 120)
			{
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
			if (character.ownedByLocalPlayer && character.charState.superArmor && projId != 200)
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
				character.addBurnTime(owner, new SpeedBurner(null), 1f);
				break;
			case 45:
				if (character != owner.character)
				{
					character.addBurnTime(owner, new SpeedBurner(null), 2f);
				}
				break;
			case 161:
			case 162:
				character.addBurnTime(owner, new Napalm(NapalmType.FireGrenade), 1f);
				break;
			case 163:
				character.addBurnTime(owner, new Napalm(NapalmType.FireGrenade), 0.5f);
				break;
			case 94:
				character.addBurnTime(owner, new RyuenjinWeapon(owner), 2f);
				break;
			case 209:
				character.addBurnTime(owner, new FlameBurner(0), 0.5f);
				break;
			case 211:
				character.addBurnTime(owner, new FlameBurner(0), 2f);
				break;
			case 213:
				character.addBurnTime(owner, new FlameBurner(0), 2f);
				break;
			case 102:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 2f);
				break;
			case 103:
				character.addBurnTime(owner, new QuakeBlazerWeapon(null), 2f);
				break;
			case 246:
				character.addBurnTime(owner, new FlameMFireballWeapon(), 1f);
				break;
			case 251:
				character.addBurnTime(owner, new FlameMOilFireWeapon(), 8f);
				break;
			case 252:
				character.addBurnTime(owner, new VelGFireWeapon(), 0.5f);
				break;
			case 217:
				character.addBurnTime(owner, new WolfSigmaHeadWeapon(), 3f);
				break;
			case 171:
				character.addBurnTime(owner, new VileFlamethrower(VileFlamethrowerType.WildHorseKick), 0.5f);
				break;
			}
			switch (projId)
			{
			case 205:
				character.addIgFreezeProgress(1f, 2);
				break;
			case 206:
				character.addIgFreezeProgress(2f, 2);
				break;
			case 207:
				character.addIgFreezeProgress(4f, 2);
				break;
			case 99:
				character.addIgFreezeProgress(3f, 2);
				break;
			case 100:
				character.freeze(2);
				flinch = 0;
				break;
			case 253:
				character.addIgFreezeProgress(2f, 2);
				break;
			case 200:
				character.barrierCooldown = 3f;
				character.barrierTime = 0f;
				break;
			case 25:
				character.addIgFreezeProgress(4f, 5);
				break;
			case 222:
				character.addIgFreezeProgress(4f, 5);
				break;
			case 116:
				character.addIgFreezeProgress(1.5f, 2);
				break;
			case 117:
				character.addIgFreezeProgress(4f, 2);
				break;
			case 172:
				character.addIgFreezeProgress(1f, 3); // Sea Dragon.
				break;
			case 189:
				if (damagingActor != null)
				{
					character.splashLaserKnockback(damagingActor.deltaPos);
				}
				break;
			case 121:
			case 143:
			case 248:
				if (character.grounded)
				{
					character.changeState(new KnockedDown((!(character.pos.x < damagingActor?.pos.x)) ? 1 : (-1)), forceChange: true);
				}
				break;
			case 142:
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
				if (weaponIndex == 7 || weaponIndex == 153)
				{
					if (character.player.isX)
					{
						character.stingChargeTime = 0f;
					}
				}
				else if (projId == 249)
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
			}
			if (weaponFlinchCooldowns.ContainsKey(weaponKillFeedIndex))
			{
				if (!character.flinchCooldown.ContainsKey(weaponKillFeedIndex))
				{
					character.flinchCooldown[weaponKillFeedIndex] = 0f;
				}
				if (character.flinchCooldown[weaponKillFeedIndex] > 0f)
				{
					flinch = 0;
				}
				else
				{
					character.flinchCooldown[weaponKillFeedIndex] = weaponFlinchCooldowns[weaponKillFeedIndex];
				}
			}
			if (projectileFlinchCooldowns.ContainsKey(projId))
			{
				int flinchKey = getFlinchKeyFromProjId(projId);
				if (!character.flinchCooldown.ContainsKey(flinchKey))
				{
					character.flinchCooldown[flinchKey] = 0f;
				}
				if (character.flinchCooldown[flinchKey] > 0f)
				{
					flinch = 0;
				}
				else
				{
					character.flinchCooldown[flinchKey] = projectileFlinchCooldowns[projId];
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
					if (projId == 19 || projId == 55 || projId == 56 || projId == 54 || projId == 155 || projId == 187 || projId == 188 || projId == 201 || projId == 202 || projId == 203 || projId == 204)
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
					if (projId == 65)
					{
						hurtDir2 = 0;
					}
					character.setHurt(hurtDir2, flinch, miniFlinchTime, spiked);
					if (weaponKillFeedIndex != 18)
					{
					}
				}
				else if (weaponKillFeedIndex == 18 || (projId == 191 && damage > 1f) || ((projId == 193 || projId == 194) && damage > 2f) || ((projId == 181 || projId == 182) && damage > 8f))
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
			float tempPush = 0;
			if (flinch > 0 && rideArmor.ownedByLocalPlayer && owner != null) {
				tempPush = 240f * ((float)flinch/26f);
				if (rideArmor.raNum == 4) {
					rideArmor.xPushVel *= 0.5f;
				}
				if (rideArmor.raNum == 2) {
					float tempSlow = 1.5f * ((float)flinch / 26f);
					if (tempSlow > rideArmor.hawkSlowTime) {
						rideArmor.hawkSlowTime = tempSlow;
					}
				}
			}
			if (damage > 1 && rideArmor.ownedByLocalPlayer && rideArmor.raNum == 2 && owner != null) {
				float tempPush2 = 80f * (damage / 5f);
				if (tempPush2 > tempPush && tempPush2 > Math.Abs(rideArmor.xPushVel)) {
					tempPush = tempPush2;
				}
				float tempSlow = 1.5f * (damage / 5f);
				if (tempSlow > rideArmor.hawkSlowTime) {
					rideArmor.hawkSlowTime = tempSlow;
				}
			}
			if (tempPush > 0) {
				float pushDirection = -victim.xDir;
				if (owner != null) {
					if (victim.pos.x > owner.character.pos.x) pushDirection = 1;
					if (victim.pos.x < owner.character.pos.x) pushDirection = -1;
				}
				rideArmor.xPushVel = pushDirection * tempPush;
			}
			if (projId == 176)
			{
				damage *= 2f;
			}
			if (damage > 0f)
			{
				victim.playSound("hurt");
			}
			
		}
		else if (maverick != null)
		{
			if (projId == 176)
			{
				damage *= 2f;
			}
			flinch = 0;
			bool isOnFlinchCooldown = false;
			if (!maverick.flinchCooldown.ContainsKey(weaponIndex) || maverick.flinchCooldown[weaponIndex] == 0f)
			{
				maverick.flinchCooldown[weaponIndex] = 1f;
			}
			else
			{
				isOnFlinchCooldown = true;
			}
			weakness = maverick.checkWeakness((WeaponIds)weaponIndex, (ProjIds)projId, out var newState);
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
					if (owner.isZero && owner.character != null && owner.ownedByLocalPlayer && !owner.character.isHyperZero() && (projId == 83 || projId == 84 || projId == 85 || projId == 86))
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
		if (!projId.HasValue)
		{
			return false;
		}
		if (projId != 193 && projId != 181 && projId != 182 && projId != 164 && projId != 79 && projId != 235 && projId != 135 && projId != 97 && projId != 98 && projId != 108 && projId != 50)
		{
			return projId == 175;
		}
		return true;
	}

	public static bool isElectric(int? projId)
	{
		if (projId != 19 && projId != 20 && projId != 54 && projId != 55 && projId != 56 && projId != 57 && projId != 97 && projId != 98 && projId != 95 && projId != 155 && projId != 200 && projId != 201 && projId != 202 && projId != 203 && projId != 204 && projId != 228)
		{
			return projId == 220;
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

	public static DamagerMessage onCrystalDamage(IDamagable damagable, Player attacker)
	{
		if (damagable is Character character && character.ownedByLocalPlayer && character.canCrystalize())
		{
			character.vel.y = 0f;
			character.changeState(new Crystalized(), forceChange: true);
		}
		return null;
	}

	public static DamagerMessage onAcidDamage(IDamagable damagable, Player attacker, float acidTime)
	{
		(damagable as Character)?.addAcidTime(attacker, acidTime);
		return null;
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
		if (damagable is Character character && !character.isInvulnerable() && !(character.charState is Hurt) && !(character.charState is Die) && character.player.alliance != attacker.alliance && !(character.charState is Stunned))
		{
			character.changeState(new Stunned(time, mashEnabled), forceChange: true);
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
			161 => true, 
			163 => true, 
			94 => true, 
			209 => true, 
			211 => true, 
			213 => true, 
			102 => true, 
			103 => true, 
			246 => true, 
			251 => true, 
			252 => true, 
			217 => true, 
			171 => true, 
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
			return projId == 236;
		}
		return true;
	}
}
