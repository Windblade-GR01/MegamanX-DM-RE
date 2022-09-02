using Lidgren.Network;

namespace MMXOnline;

public class RPCMakeSpectator : RPC
{
	public RPCMakeSpectator()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isServerMessage = true;
	}

	public void sendRpc(int playerId, bool makeSpectator)
	{
		Global.serverClient?.rpc(this, (byte)playerId, (byte)((!makeSpectator) ? 1 : 0));
	}
}
