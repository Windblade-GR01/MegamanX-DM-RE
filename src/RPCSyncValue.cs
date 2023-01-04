using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncValue : RPC
{
	public RPCSyncValue()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}

	public override void invoke(params byte[] arguments)
	{
		float syncValue = BitConverter.ToSingle(arguments, 0);
		Global.level.hostSyncValue = syncValue;
	}

	public void sendRpc(float syncValue)
	{
		byte[] bytes = BitConverter.GetBytes(syncValue);
		Global.serverClient?.rpc(this, bytes[0], bytes[1], bytes[2], bytes[3]);
	}
}
