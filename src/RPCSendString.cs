using Lidgren.Network;

namespace MMXOnline;

public class RPCSendString : RPC
{
	public RPCSendString()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}
}
