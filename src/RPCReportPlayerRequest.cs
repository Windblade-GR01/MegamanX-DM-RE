using Lidgren.Network;

namespace MMXOnline;

public class RPCReportPlayerRequest : RPC
{
	public RPCReportPlayerRequest()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
		isServerMessage = true;
	}

	public override void invoke(string playerName)
	{
	}
}
