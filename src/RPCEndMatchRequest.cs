using Lidgren.Network;

namespace MMXOnline;

public class RPCEndMatchRequest : RPC
{
	public RPCEndMatchRequest()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		if (Global.isHost && Global.level?.gameMode != null)
		{
			Global.level.gameMode.noContest = true;
		}
	}

	public void sendRpc()
	{
		Global.serverClient?.rpc(this);
	}
}
