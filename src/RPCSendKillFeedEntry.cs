using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCSendKillFeedEntry : RPC
{
	public RPCSendKillFeedEntry()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string message)
	{
		RPCKillFeedEntryResponse response = JsonConvert.DeserializeObject<RPCKillFeedEntryResponse>(message);
		Player player = null;
		if (response.playerId.HasValue)
		{
			player = Global.level.getPlayerById(response.playerId.Value);
		}
		Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(response.message, response.alliance, player));
	}
}
