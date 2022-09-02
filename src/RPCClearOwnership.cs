using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCClearOwnership : RPC
{
	public RPCClearOwnership()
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
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null)
		{
			actor.ownedByLocalPlayer = false;
		}
	}

	public void sendRpc(ushort? netId)
	{
		if (netId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
			Global.serverClient?.rpc(this, netIdBytes[0], netIdBytes[1]);
		}
	}
}
