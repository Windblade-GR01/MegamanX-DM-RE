using Lidgren.Network;

namespace MMXOnline;

public class RPCPeriodicServerPing : RPC
{
	public RPCPeriodicServerPing()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}
}
