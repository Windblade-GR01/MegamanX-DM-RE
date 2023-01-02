using System;
using System.Collections.Generic;
using System.Linq;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCreateAnim : RPC
{
	public RPCCreateAnim()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netProjByte = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		int spriteIndex = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		float xPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[4],
			arguments[5],
			arguments[6],
			arguments[7]
		}, 0);
		float yPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[8],
			arguments[9],
			arguments[10],
			arguments[11]
		}, 0);
		int xDir = arguments[12] - 128;
		if (!Global.spriteNames.InRange(spriteIndex))
		{
			return;
		}
		if (Global.spriteNames[spriteIndex] == "parasitebomb_latch_start")
		{
			new ParasiteAnim(new Point(xPos, yPos), Global.spriteNames[spriteIndex], netProjByte, sendRpc: false, ownedByLocalPlayer: false);
			return;
		}
		RPCAnimModel extendedAnimModel = null;
		Actor zIndexRelActor = null;
		if (arguments.Length > 13)
		{
			List<byte> argumentsList = arguments.ToList();
			extendedAnimModel = Helpers.deserialize<RPCAnimModel>(argumentsList.GetRange(13, argumentsList.Count - 13).ToArray());
			if (extendedAnimModel.zIndexRelActorNetId.HasValue)
			{
				zIndexRelActor = Global.level.getActorByNetId(extendedAnimModel.zIndexRelActorNetId.Value);
			}
		}
		new Anim(new Point(xPos, yPos), Global.spriteNames[spriteIndex], xDir, netProjByte, destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer: false, null, extendedAnimModel?.zIndex, zIndexRelActor, extendedAnimModel?.fadeIn ?? false, extendedAnimModel?.hasRaColorShader ?? false);
	}
}
