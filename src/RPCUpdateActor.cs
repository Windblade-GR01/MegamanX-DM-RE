using System;
using System.Collections.Generic;
using System.Linq;
using Lidgren.Network;

namespace MMXOnline;

public class RPCUpdateActor : RPC
{
	public RPCUpdateActor()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}

	public override void invoke(params byte[] arguments)
	{
		if (Global.level == null || !Global.level.started)
		{
			return;
		}
		int i = 0;
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[i],
			arguments[i + 1]
		}, 0);
		byte num = arguments[i + 2];
		i += 3;
		List<bool> maskBools = (from s in Convert.ToString(num, 2)
			select s.Equals('1')).ToList();
		while (maskBools.Count < 8)
		{
			maskBools.Insert(0, item: false);
		}
		float? xPos = null;
		float? yPos = null;
		float? xScale = null;
		float? yScale = null;
		int? spriteIndex = null;
		int? frameIndex = null;
		bool visible = maskBools[5];
		int? xDir = (maskBools[6] ? 1 : (-1));
		int? yDir = (maskBools[7] ? 1 : (-1));
		float? angle = null;
		if (maskBools[0])
		{
			xPos = BitConverter.ToSingle(new byte[4]
			{
				arguments[i],
				arguments[i + 1],
				arguments[i + 2],
				arguments[i + 3]
			}, 0);
			i += 4;
		}
		if (maskBools[1])
		{
			yPos = BitConverter.ToSingle(new byte[4]
			{
				arguments[i],
				arguments[i + 1],
				arguments[i + 2],
				arguments[i + 3]
			}, 0);
			i += 4;
		}
		if (maskBools[2])
		{
			xScale = (float)(int)arguments[i++] / 20f;
			yScale = (float)(int)arguments[i++] / 20f;
		}
		if (maskBools[3])
		{
			frameIndex = arguments[i];
			i++;
		}
		if (maskBools[4])
		{
			angle = BitConverter.ToSingle(new byte[4]
			{
				arguments[i],
				arguments[i + 1],
				arguments[i + 2],
				arguments[i + 3]
			}, 0);
			i += 4;
		}
		spriteIndex = BitConverter.ToUInt16(new byte[2]
		{
			arguments[i],
			arguments[i + 1]
		}, 0);
		i += 2;

		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null && !actor.ownedByLocalPlayer) {
			try {
				if (spriteIndex.HasValue) {
					actor.netSpriteIndex = spriteIndex.Value;
				}
				if (xPos.HasValue) {
					actor.netXPos = xPos.Value;
				}
				if (yPos.HasValue) {
					actor.netYPos = yPos.Value;
				}
				if (frameIndex.HasValue) {
					actor.netFrameIndex = frameIndex.Value;
				}
				if (xDir.HasValue) {
					actor.netXDir = xDir.Value;
				}
				if (yDir.HasValue) {
					actor.netYDir = yDir.Value;
				}
				if (angle.HasValue) {
					actor.netAngle = angle.Value;
				}
				if (xScale.HasValue) {
					actor.xScale = xScale.Value;
				}
				if (yScale.HasValue) {
					actor.yScale = yScale.Value;
				}
				actor.visible = visible;
				if (i >= arguments.Length) {
					return;
				}
				if (actor is Character character)
				{
					List<bool> charMaskBools = (from s in Convert.ToString(arguments[i++], 2)
						select s.Equals('1')).ToList();
					while (charMaskBools.Count < 8)
					{
						charMaskBools.Insert(0, item: false);
					}
					int weaponIndex = arguments[i++];
					int health4 = arguments[i++];
					int maxHealth = arguments[i++];
					int ammo = arguments[i++];
					int charIndex = arguments[i++];
					int alliance = arguments[i++];
					int netCharState1 = arguments[i++];
					int netCharState2 = arguments[i++];
					character.player.changeWeaponFromWi(weaponIndex);
					character.player.health = health4;
					character.player.maxHealth = maxHealth;
					if (character.player.isZero)
					{
						character.player.zeroGigaAttackWeapon.ammo = ammo;
					}
					else if (character.player.isX)
					{
						character.player.weapon.ammo = ammo;
					}
					else if (character.player.isVile)
					{
						character.player.vileAmmo = ammo;
					}
					else if (character.player.isSigma)
					{
						character.player.sigmaAmmo = ammo;
					}
					character.player.charNum = charIndex;
					character.player.alliance = alliance;
					character.netCharState1 = (byte)netCharState1;
					character.netCharState2 = (byte)netCharState2;
					if (charMaskBools[0])
					{
						byte armorByte = arguments[i++];
						byte armorByte2 = arguments[i++];
						character.player.armorFlag = BitConverter.ToUInt16(new byte[2] { armorByte, armorByte2 });
					}
					if (charMaskBools[1])
					{
						byte cannonByte = arguments[i++];
						character.cannonAimNum = cannonByte;
					}
					if (charMaskBools[2])
					{
						int axlArmAngle = arguments[i++];
						character.netArmAngle = axlArmAngle * 2;
						byte netAxlArmSpriteIndexByte = arguments[i++];
						byte netAxlArmSpriteIndexByte2 = arguments[i++];
						character.netAxlArmSpriteIndex = BitConverter.ToUInt16(new byte[2] { netAxlArmSpriteIndexByte, netAxlArmSpriteIndexByte2 });
						int axlBulletType = arguments[i++];
						character.player.axlBulletType = axlBulletType;
					}
					if (charMaskBools[3])
					{
						byte acidTime = arguments[i++];
						character.acidTime = (float)(int)acidTime / 20f;
					}
					else
					{
						character.acidTime = 0f;
					}
					if (charMaskBools[4])
					{
						byte burnTime = arguments[i++];
						character.burnTime = (float)(int)burnTime / 20f;
					}
					else
					{
						character.burnTime = 0f;
					}
					if (charMaskBools[5])
					{
						byte chargeTime2 = arguments[i++];
						character.chargeTime = (float)(int)chargeTime2 / 20f;
					}
					else
					{
						character.chargeTime = 0f;
					}
					if (charMaskBools[6])
					{
						byte igFreezeProgress = arguments[i++];
						character.igFreezeProgress = (float)(int)igFreezeProgress / 20f;
					}
					else
					{
						character.igFreezeProgress = 0f;
					}
					if (charMaskBools[7])
					{
						byte oilTime = arguments[i++];
						character.oilTime = (float)(int)oilTime / 20f;
						byte infectedTime = arguments[i++];
						character.infectedTime = (float)(int)infectedTime / 20f;
						byte vaccineTime = arguments[i++];
						character.vaccineTime = (float)(int)vaccineTime / 20f;
					}
					else
					{
						character.oilTime = 0f;
						character.infectedTime = 0f;
						character.vaccineTime = 0f;
					}
					byte raNetIdByte = arguments[i++];
					byte raNetIdByte2 = arguments[i++];
					ushort raNetId = BitConverter.ToUInt16(new byte[2] { raNetIdByte, raNetIdByte2 });
					RideArmor rideArmor = Global.level.getActorByNetId(raNetId) as RideArmor;
					character.rideArmor = rideArmor;
					if (character.rideArmor != null)
					{
						character.rideArmor.health = ammo;
					}
					if (Global.level.supportsRideChasers)
					{
						byte rcNetIdByte = arguments[i++];
						byte rcNetIdByte2 = arguments[i++];
						ushort rcNetId = BitConverter.ToUInt16(new byte[2] { rcNetIdByte, rcNetIdByte2 });
						RideChaser rideChaser = Global.level.getActorByNetId(rcNetId) as RideChaser;
						character.rideChaser = rideChaser;
						if (character.rideChaser != null)
						{
							character.rideChaser.zIndex = character.zIndex - 10;
							character.rideChaser.health = ammo;
						}
					}
				}
				else if (actor is Maverick maverick)
				{
					byte alpha = arguments[i++];
					byte health3 = arguments[i++];
					byte invulnTime = arguments[i++];
					maverick.alpha = (float)(int)alpha / 100f;
					maverick.health = (int)health3;
					maverick.invulnTime = (float)(int)invulnTime / 20f;
					if (actor is StingChameleon sc)
					{
						byte isInvisible = arguments[i++];
						sc.isInvisible = isInvisible == 1;
					}
					else if (actor is WireSponge ws)
					{
						float chargeTime = BitConverter.ToSingle(new byte[4]
						{
							arguments[i],
							arguments[i + 1],
							arguments[i + 2],
							arguments[i + 3]
						}, 0);
						i += 4;
						ws.chargeTime = chargeTime;
					}
					else if (actor is WheelGator wg)
					{
						int damageEaten = arguments[i++];
						wg.damageEaten = (float)damageEaten;
					}
					else if (actor is MorphMothCocoon mmc)
					{
						int scrapAbsorbed = arguments[i++];
						mmc.scrapAbsorbed = scrapAbsorbed;
						float latchPosX = BitConverter.ToSingle(new byte[4]
						{
							arguments[i],
							arguments[i + 1],
							arguments[i + 2],
							arguments[i + 3]
						}, 0);
						i += 4;
						float latchPosY = BitConverter.ToSingle(new byte[4]
						{
							arguments[i],
							arguments[i + 1],
							arguments[i + 2],
							arguments[i + 3]
						}, 0);
						i += 4;
						mmc.latchPos = new Point(latchPosX, latchPosY);
					}
					else if (actor is MagnaCentipede ms && arguments[i++] == 1 != ms.reversedGravity)
					{
						ms.reverseGravity();
					}
				}
				else if (actor is RideArmor ra)
				{
					int raNum = arguments[i++];
					ra.setRaNum(raNum);
					switch (arguments[i++])
					{
					case 0:
						ra.character = null;
						break;
					case 1:
						ra.character = ra.netOwner?.character;
						break;
					}
					int neutralId2 = arguments[i++];
					ra.neutralId = neutralId2;
					int health2 = arguments[i++];
					ra.health = health2;
					ra.setColorShaders();
				}
				else if (actor is RideChaser rc)
				{
					int drawState = arguments[i++];
					rc.drawState = drawState;
					switch (arguments[i++])
					{
					case 0:
						rc.character = null;
						break;
					case 1:
						rc.character = rc.netOwner?.character;
						break;
					}
					int neutralId = arguments[i++];
					rc.neutralId = neutralId;
					int health = arguments[i++];
					rc.health = health;
				}
				else if (actor is Flag flag)
				{
					byte chrNetIdByte1 = arguments[i++];
					byte chrNetIdByte2 = arguments[i++];
					byte hasUpdraftByte = arguments[i++];
					byte pickedUpOnce = arguments[i++];
					int timeDropped = arguments[i++];
					ushort chrNetId = BitConverter.ToUInt16(new byte[2] { chrNetIdByte1, chrNetIdByte2 });
					if (chrNetId != 0)
					{
						if (Global.level.getActorByNetId(chrNetId) is Character chr && chr.ctfFlag == null)
						{
							chr.onFlagPickup(flag);
						}
					}
					else
					{
						foreach (Player player in Global.level.players)
						{
							if (player?.character != null && player.character.ctfFlag == flag)
							{
								player.character.ctfFlag = null;
							}
						}
					}
					flag.nonOwnerHasUpdraft = hasUpdraftByte == 1;
					flag.pickedUpOnce = pickedUpOnce == 1;
					flag.timeDropped = timeDropped;
				}
				else if (actor is WSpongeSideChainProj sideChain)
				{
					float originX2 = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					float originY2 = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					sideChain.netOrigin = new Point(originX2, originY2);
				}
				else if (actor is WSpongeUpChainProj upChain)
				{
					float originX = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					float originY = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					upChain.netOrigin = new Point(originX, originY);
				}
				else if (actor is BBuffaloBeamProj bbBeamProj)
				{
					float x2 = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					float y2 = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					bbBeamProj.setStartPos(new Point(x2, y2));
				}
				else if (actor is MorphMBeamProj beamProj)
				{
					float x = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					float y = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					beamProj.setEndPos(new Point(x, y));
				}
				else if (actor is ViralSigmaBeamProj vsBeamProj)
				{
					float botY = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					vsBeamProj.bottomY = botY;
				}
				else if (actor is KaiserSigmaBeamProj ksBeamProj)
				{
					float beamAngle = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					float beamWidth = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					ksBeamProj.beamAngle = beamAngle;
					ksBeamProj.beamWidth = beamWidth;
				}
				else if (actor is GBeetleGravityWellProj wellProj)
				{
					int state = arguments[i++];
					wellProj.state = state;
					float radiusFactor = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					wellProj.radiusFactor = radiusFactor;
					float maxRadius = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					i += 4;
					wellProj.maxRadius = maxRadius;
				}
				else if (actor is VoltCSuckProj voltcSuckProj)
				{
					ushort voltCatfishNetId = BitConverter.ToUInt16(new byte[2]
					{
						arguments[i],
						arguments[i + 1]
					}, 0);
					i += 2;
					voltcSuckProj.vc = Global.level.getActorByNetId(voltCatfishNetId) as VoltCatfish;
				}
				else if (actor is BHornetCursorProj cursorProj)
				{
					ushort targetNetId2 = BitConverter.ToUInt16(new byte[2]
					{
						arguments[i],
						arguments[i + 1]
					}, 0);
					i += 2;
					cursorProj.target = Global.level.getActorByNetId(targetNetId2);
				}
				else if (actor is BHornetBeeProj beeProj)
				{
					ushort targetNetId = BitConverter.ToUInt16(new byte[2]
					{
						arguments[i],
						arguments[i + 1]
					}, 0);
					i += 2;
					beeProj.latchTarget = Global.level.getActorByNetId(targetNetId);
				}
				else if (actor is HexaInvoluteProj hiProj)
				{
					float hiAng = BitConverter.ToSingle(new byte[4]
					{
						arguments[i],
						arguments[i + 1],
						arguments[i + 2],
						arguments[i + 3]
					}, 0);
					hiProj.ang = hiAng;
				}
				actor.lastNetUpdate = Global.time;
			} catch (IndexOutOfRangeException exception) {
				string actorType = actor.GetType().ToString();
				string actorSpr = "NULL";
				if (actor.sprite?.name != null) {
					actorSpr = actor.sprite.name;
				}

				string msg = "Actor type: " + actorType + "\n" +
					"sprite: " + actorSpr + "\n" +
					"args len: " + arguments.Length.ToString() + "\n" +
					"itr pos: " + i.ToString() + "\n" +
					"netId: " + netId.ToString();
				exception.Data["UserMessage"] += msg;

				try {
					string netIdDump = Global.level.getNetIdDump();
					//Helpers.WriteToFile("netIdDump.txt", netIdDump);
					exception.Data["UserMessage"] += "\n\nNetIds written to file.";

					exception.Data["DataDump"] += netIdDump;
				} catch {
					exception.Data["UserMessage"] += "\n\nNetIds could not be recovered.";
				}

				throw;
			}
			// HyperDM flags.
			if (actor is Character chara) {
				if (chara.player.isX) {
					byte overclockStatus = arguments[i++];
					byte overclockBlinkStatus = arguments[i++];
					chara.overclockNetUpdate(overclockStatus, overclockBlinkStatus);
				}
				else if (chara.player.isVile) {
					byte lastStandByte = arguments[i++];
					byte sparkStacks = arguments[i++];
					byte fcStacks = arguments[i++];
					chara.isLastStand = lastStandByte == 1 ? true : false;
					chara.shiningSparkStacks = sparkStacks / 4f;
					chara.frozenCastleDrawStacks = fcStacks / 10f;
				}
				byte shieldHP = arguments[i++];
				byte specialStateByte = arguments[i++];

				chara.player.shieldHealth = shieldHP;
				chara.specialState = specialStateByte;
			}
			if (actor is Maverick mboss) {
				byte shieldHP = arguments[i++];
				byte inGrabState = arguments[i++];
				byte grounded = arguments[i++];
				mboss.shieldHealth = shieldHP;
				mboss.isInGrabState = (inGrabState == 1 ? true : false);
				mboss.grounded = (grounded == 1 ? true : false);;
			}
			if (actor is RideArmor rarmor) {
				byte shieldHP = arguments[i++];
				byte isPilot = arguments[i++];
				rarmor.goliathHealth = shieldHP;
				rarmor.isPilotRide = isPilot == 1 ? true : false;
			}
		}
		if (actor == null)
		{
			int? playerId = Player.getPlayerIdFromCharNetId(netId);
			if (playerId.HasValue && Global.level.getPlayerById(playerId.Value) != null)
			{
				Global.level.addFailedSpawn(playerId.Value, new Point(xPos.GetValueOrDefault(), yPos.GetValueOrDefault()), xDir ?? 1, netId);
			}
		}
	}
}
