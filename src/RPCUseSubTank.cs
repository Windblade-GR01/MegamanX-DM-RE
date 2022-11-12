using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCUseSubTank : RPC
{
	public RPCUseSubTank()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		int subtankHealAmount = arguments[2];
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null)
		{
			if (actor is Character chr)
			{
				chr.netSubtankHealAmount = subtankHealAmount;
			}
			if (actor is Maverick mvk)
			{
				mvk.netSubtankHealAmount = subtankHealAmount;
			}
		}
	}

	public void sendRpc(ushort? netId, int subtankHealAmount)
	{
		if (netId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
			//Global.serverClient?.rpc(this, netIdBytes[0], netIdBytes[1], (byte)subtankHealAmount);
			RPC.hdmCustomRPC.sendRpc(0, new Byte[] { netIdBytes[0], netIdBytes[1], (byte)subtankHealAmount });
		}
	}
}
