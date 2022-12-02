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
			spriteIndex = BitConverter.ToUInt16(new byte[2]
			{
				arguments[i],
				arguments[i + 1]
			}, 0);
			i += 2;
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
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null && !actor.ownedByLocalPlayer)
		{
			if (spriteIndex.HasValue)
			{
				actor.netSpriteIndex = spriteIndex.Value;
			}
			if (xPos.HasValue)
			{
				actor.netXPos = xPos.Value;
			}
			if (yPos.HasValue)
			{
				actor.netYPos = yPos.Value;
			}
			if (frameIndex.HasValue)
			{
				actor.netFrameIndex = frameIndex.Value;
			}
			if (xDir.HasValue)
			{
				actor.netXDir = xDir.Value;
			}
			if (yDir.HasValue)
			{
				actor.netYDir = yDir.Value;
			}
			if (angle.HasValue)
			{
				actor.netAngle = angle.Value;
			}
			actor.visible = visible;
			if (actor is Character character)
			{
				List<bool> charMaskBools = (from s in Convert.ToString(arguments[i++], 2)
					select s.Equals('1')).ToList();
				while (charMaskBools.Count < 8)
				{
					charMaskBools.Insert(0, item: false);
				}
				int weaponIndex = arguments[i++];
				int health3 = arguments[i++];
				int maxHealth = arguments[i++];
				int ammo = arguments[i++];
				int charIndex = arguments[i++];
				int alliance = arguments[i++];
				int netCharState1 = arguments[i++];
				int netCharState2 = arguments[i++];
				character.player.changeWeaponFromWi(weaponIndex);
				character.player.health = health3;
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
					byte raNetIdByte = arguments[i++];
					byte raNetIdByte2 = arguments[i++];
					ushort raNetId = BitConverter.ToUInt16(new byte[2] { raNetIdByte, raNetIdByte2 });
					RideArmor rideArmor = Global.level.getActorByNetId(raNetId) as RideArmor;
					character.rideArmor = rideArmor;
					if (character.rideArmor != null)
					{
						character.rideArmor.health = ammo;
					}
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
				}
				else
				{
					character.oilTime = 0f;
				}
			}
			else if (actor is Maverick maverick)
			{
				byte alpha = arguments[i++];
				byte health2 = arguments[i++];
				byte invulnTime = arguments[i++];
				maverick.alpha = (float)(int)alpha / 100f;
				maverick.health = (int)health2;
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
					wg.damageEaten = (float)damageEaten / 10f;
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
				int neutralId = arguments[i++];
				ra.neutralId = neutralId;
				int health = arguments[i++];
				ra.health = health;
			}
			else if (actor is Flag flag)
			{
				if (arguments[i] > arguments.Length-1) {
					return; // TODO: Check why this is even posible at all.
				}
				byte chrNetIdByte1 = arguments[i++];
				byte chrNetIdByte2 = arguments[i++];
				byte hasUpdraftByte = arguments[i++];
				byte pickedUpOnce = arguments[i++];
				int timeDropped = arguments[i++];
				ushort chrNetId = BitConverter.ToUInt16(new byte[2] { chrNetIdByte1, chrNetIdByte2 });
				if (chrNetId != 0)
				{
					if (Global.level.getActorByNetId(chrNetId) is Character chr && chr.flag == null)
					{
						chr.onFlagPickup(flag);
					}
				}
				else
				{
					foreach (Player player in Global.level.players)
					{
						if (player?.character != null && player.character.flag == flag)
						{
							player.character.flag = null;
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
			else if (actor is BCrabShieldProj || actor is BCrabSummonBubbleProj)
			{
				int xScale = arguments[i++];
				int yScale = arguments[i++];
				actor.xScale = (float)xScale / 20f;
				actor.yScale = (float)yScale / 20f;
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
			actor.lastNetUpdate = Global.time;
		}

		// HyperDM flags.
		if (actor is Character chara) {
			if (chara.player.isX) {
				byte overclockStatus = arguments[i++];
				byte overclockBlinkStatus = arguments[i++];
				byte isInXtremeDashByte = arguments[i++];
				chara.overclockNetUpdate(overclockStatus, overclockBlinkStatus);
				chara.isInXtremeDash = isInXtremeDashByte == 1 ? true : false;
			}
			else if (chara.player.isVile) {
				byte lastStandByte = arguments[i++];
				chara.isLastStand = lastStandByte == 1 ? true : false;
			}
			byte shieldHP = arguments[i++];
			chara.player.shieldHealth = shieldHP;
		}
		if (actor is Maverick mboss) {
			byte shieldHP = arguments[i++];
			mboss.shieldHealth = shieldHP;
		}
		if (actor is RideArmor rarmor) {
			byte shieldHP = arguments[i++];
			byte isPilot = arguments[i++];
			rarmor.goliathHealth = shieldHP;
			rarmor.isPilotRide = isPilot == 1 ? true : false;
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
