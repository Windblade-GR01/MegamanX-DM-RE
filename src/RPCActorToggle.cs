using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCActorToggle : RPC
{
	public RPCActorToggle()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		RPCActorToggleType toggleId = (RPCActorToggleType)arguments[2];
		switch (toggleId)
		{
		case RPCActorToggleType.CrackedWallDamage:
			if (Global.isHost)
			{
				byte crackedWallId = arguments[0];
				byte damage = arguments[1];
				Global.level.getCrackedWallById(crackedWallId)?.applyDamage(null, null, (int)damage, null);
			}
			return;
		case RPCActorToggleType.CrackedWallDestroy:
		{
			byte crackedWallId2 = arguments[0];
			Global.level.getCrackedWallById(crackedWallId2)?.destroySelf();
			return;
		}
		}
		ushort netId = BitConverter.ToUInt16(arguments, 0);
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor == null)
		{
			return;
		}
		switch (toggleId)
		{
		case RPCActorToggleType.SonicSlicerBounce:
			actor.playSound("dingX2");
			new Anim(actor.pos, "sonicslicer_sparks", actor.xDir, null, destroyOnEnd: true);
			return;
		case RPCActorToggleType.StartGravityWell:
			if (actor is GravityWellProjCharged gw)
			{
				gw.started = true;
				return;
			}
			break;
		}
		switch (toggleId)
		{
		case RPCActorToggleType.AddWolfSigmaMusicSource:
			actor.addMusicSource("wolfsigma", actor.pos.addxy(0f, -75f), moveWithActor: false);
			return;
		case RPCActorToggleType.AddDrLightMusicSource:
			actor.addMusicSource("drlight", actor.getCenterPos(), moveWithActor: false);
			return;
		case RPCActorToggleType.AddDrDopplerMusicSource:
			actor.addMusicSource("drdoppler", actor.getCenterPos(), moveWithActor: false);
			return;
		case RPCActorToggleType.AddGoliathMusicSource:
			actor.addMusicSource("goliath", actor.getCenterPos(), moveWithActor: true);
			return;
		case RPCActorToggleType.AddViralSigmaMusicSource:
			actor.addMusicSource("viralsigma", actor.getCenterPos(), moveWithActor: true);
			return;
		case RPCActorToggleType.AddKaiserSigmaMusicSource:
			actor.destroyMusicSource();
			actor.addMusicSource("kaisersigma", actor.getCenterPos(), moveWithActor: true);
			return;
		case RPCActorToggleType.AddKaiserViralSigmaMusicSource:
			actor.destroyMusicSource();
			actor.addMusicSource("kaisersigmavirus", actor.getCenterPos(), moveWithActor: true);
			return;
		case RPCActorToggleType.StartMechSelfDestruct:
			if (actor is RideArmor ra)
			{
				ra.selfDestructTime = Global.spf;
				return;
			}
			break;
		}
		switch (toggleId)
		{
		case RPCActorToggleType.ShakeCamera:
			actor.shakeCamera();
			break;
		case RPCActorToggleType.ReverseRocketPunch:
			if (actor is RocketPunchProj rpp)
			{
				rpp.reversed = true;
			}
			break;
		case RPCActorToggleType.DropFlagManual:
			if (Global.isHost && actor is Character chr3)
			{
				chr3.dropFlag();
				chr3.dropFlagCooldown = 1f;
			}
			break;
		case RPCActorToggleType.AwardScrap:
			if (actor is Character chr2)
			{
				chr2.player.scrap += 5;
			}
			break;
		case RPCActorToggleType.MorphMothCocoonSelfDestruct:
			if (actor is MorphMothCocoon mmc)
			{
				mmc.selfDestructTime = 0.1f;
			}
			break;
		case RPCActorToggleType.ChangeToParriedState:
			(actor as Character)?.changeState(new ParriedState(), forceChange: true);
			break;
		case RPCActorToggleType.KaiserShellFadeOut:
			(actor as Anim)?.setFadeOut(0.25f);
			break;
		case RPCActorToggleType.AddVaccineTime:
			(actor as Character)?.addVaccineTime(2f);
			break;
		case RPCActorToggleType.ActivateBlackZero2:
			if (actor is Character chr)
			{
				chr.blackZeroTime = 9999f;
			}
			break;
		}
	}

	public void sendRpc(ushort? netId, RPCActorToggleType toggleType)
	{
		if (netId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
			Global.serverClient?.rpc(this, netIdBytes[0], netIdBytes[1], (byte)toggleType);
		}
	}

	public void sendRpcDamageCw(byte crackedWallId, byte damage)
	{
		Global.serverClient?.rpc(this, crackedWallId, damage, 2);
	}

	public void sendRpcDestroyCw(byte crackedWallId)
	{
		Global.serverClient?.rpc(this, crackedWallId, 0, 3);
	}
}
