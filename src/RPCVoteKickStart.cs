using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCVoteKickStart : RPC
{
	public RPCVoteKickStart()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string kickPlayerJson)
	{
		RPCKickPlayerJson rpcKickPlayerObj = JsonConvert.DeserializeObject<RPCKickPlayerJson>(kickPlayerJson);
		Player player = Global.level.getPlayerByName(rpcKickPlayerObj.playerName);
		if (player != null)
		{
			VoteKick.sync(player, rpcKickPlayerObj.type, rpcKickPlayerObj.banTimeMinutes, rpcKickPlayerObj.banReason);
		}
	}
}
