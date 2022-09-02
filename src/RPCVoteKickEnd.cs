using Lidgren.Network;

namespace MMXOnline;

public class RPCVoteKickEnd : RPC
{
	public RPCVoteKickEnd()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		Global.level.gameMode.currentVoteKick = null;
	}
}
