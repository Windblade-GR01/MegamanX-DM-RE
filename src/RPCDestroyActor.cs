using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCDestroyActor : RPC
{
	public RPCDestroyActor()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableUnordered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		int spriteIndex = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		int soundIndex = arguments[4];
		string destroySprite = null;
		string destroySound = null;
		if (spriteIndex < Global.spriteNames.Count)
		{
			destroySprite = Global.spriteNames[spriteIndex];
		}
		if (soundIndex < Global.soundNames.Count)
		{
			destroySound = Global.soundNames[soundIndex];
		}
		float x = BitConverter.ToSingle(new byte[4]
		{
			arguments[5],
			arguments[6],
			arguments[7],
			arguments[8]
		}, 0);
		float y = BitConverter.ToSingle(new byte[4]
		{
			arguments[9],
			arguments[10],
			arguments[11],
			arguments[12]
		}, 0);
		Point destroyPos = new Point(x, y);
		bool favorDefenderProjDestroy = arguments[13] == 1;
		float speed = BitConverter.ToSingle(new byte[4]
		{
			arguments[14],
			arguments[15],
			arguments[16],
			arguments[17]
		}, 0);
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null)
		{
			Projectile proj = actor as Projectile;
			if (proj != null && speed > 0f && favorDefenderProjDestroy)
			{
				proj.moveToPosThenDestroy(destroyPos, speed);
				return;
			}
			if (actor is FrostShieldProj fsp)
			{
				fsp.noSpawn = true;
			}
			actor.changePos(destroyPos);
			if (actor is Character)
			{
				(actor as Character).destroySelf(destroySprite, destroySound, rpc: true);
			}
			else if (actor is RollingShieldProjCharged)
			{
				(actor as RollingShieldProjCharged).destroySelf(destroySprite, destroySound, rpc: true);
			}
			else
			{
				actor.destroySelf(destroySprite, destroySound, rpc: true);
			}
		}
		else
		{
			Global.level.bufferedDestroyActors.Add(new BufferedDestroyActor(netId, destroySprite, destroySound));
		}
	}

	public void sendRpc(ushort netId, ushort spriteIndex, byte soundIndex, Point pos, bool favorDefenderProjDestroy, float speed)
	{
		byte[] netIdBytes = BitConverter.GetBytes(netId);
		byte[] spriteIndexBytes = BitConverter.GetBytes(spriteIndex);
		byte[] xBytes = BitConverter.GetBytes(pos.x);
		byte[] yBytes = BitConverter.GetBytes(pos.y);
		byte[] speedBytes = BitConverter.GetBytes(speed);
		Global.serverClient?.rpc(RPC.destroyActor, netIdBytes[0], netIdBytes[1], spriteIndexBytes[0], spriteIndexBytes[1], soundIndex, xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], (byte)(favorDefenderProjDestroy ? 1u : 0u), speedBytes[0], speedBytes[1], speedBytes[2], speedBytes[3]);
	}
}
