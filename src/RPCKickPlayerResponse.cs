using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCKickPlayerResponse : RPC
{
	public RPCKickPlayerResponse()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string kickPlayerJson)
	{
		RPCKickPlayerJson kickPlayerObj = JsonConvert.DeserializeObject<RPCKickPlayerJson>(kickPlayerJson);
		if (kickPlayerObj.playerName == Global.level.mainPlayer.name)
		{
			Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.Kicked, null, kickPlayerObj.banReason, null);
			return;
		}
		string kickMsg = $"{kickPlayerObj.playerName} was kicked for reason: {kickPlayerObj.banReason}.";
		Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(kickMsg, null, null, alwaysShow: true));
	}
}
