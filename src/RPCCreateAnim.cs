using System;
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
		Anim anim = new Anim(new Point(xPos, yPos), Global.spriteNames[spriteIndex], xDir, netProjByte, destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer: false);
		if (Global.spriteNames[spriteIndex] == "hover_exhaust")
		{
			anim.setzIndex(-2000100L);
		}
	}
}
