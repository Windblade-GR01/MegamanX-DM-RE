using Lidgren.Network;

namespace MMXOnline;

public class RPCVoteKick : RPC
{
	public RPCVoteKick()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		if (Global.level.gameMode.currentVoteKick != null)
		{
			if (arguments[0] == 0)
			{
				Global.level.gameMode.currentVoteKick.yesVotes++;
			}
			else
			{
				Global.level.gameMode.currentVoteKick.noVotes++;
			}
		}
	}
}
