using System;
using System.Globalization;
using System.Linq;
using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCReportPlayerResponse : RPC
{
	public RPCReportPlayerResponse()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string json)
	{
		ReportedPlayer reportedPlayer = JsonConvert.DeserializeObject<ReportedPlayer>(json);
		reportedPlayer.chatHistory = Global.level.gameMode.chatMenu.chatHistory.Select((ChatEntry c) => c.getDisplayMessage()).ToList();
		reportedPlayer.timestamp = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
		reportedPlayer.description = "";
		Helpers.WriteToFile(reportedPlayer.getFileName(), JsonConvert.SerializeObject(reportedPlayer));
	}
}
