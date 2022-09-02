using Lidgren.Network;

namespace MMXOnline;

public class RPCUpdateStarted : RPC
{
	public RPCUpdateStarted()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isServerMessage = true;
	}
}
