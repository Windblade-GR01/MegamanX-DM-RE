using Lidgren.Network;

namespace MMXOnline;

public class RPCRemoveBot : RPC
{
	public RPCRemoveBot()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isServerMessage = true;
	}

	public void sendRpc(int playerId)
	{
		Global.serverClient?.rpc(this, (byte)playerId);
	}
}
