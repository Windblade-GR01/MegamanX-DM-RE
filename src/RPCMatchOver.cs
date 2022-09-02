using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCMatchOver : RPC
{
	public RPCMatchOver()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string message)
	{
		RPCMatchOverResponse rpcMatchOverResponse = JsonConvert.DeserializeObject<RPCMatchOverResponse>(message);
		Global.level?.gameMode?.matchOverRpc(rpcMatchOverResponse);
	}
}
