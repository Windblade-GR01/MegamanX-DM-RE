using Lidgren.Network;

namespace MMXOnline;

public class RPCKickPlayerRequest : RPC
{
	public RPCKickPlayerRequest()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
		isServerMessage = true;
	}

	public override void invoke(string playerName)
	{
	}
}
