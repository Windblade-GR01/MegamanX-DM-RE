using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCSendChatMessage : RPC
{
	public RPCSendChatMessage()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string message)
	{
		ChatEntry response = JsonConvert.DeserializeObject<ChatEntry>(message);
		Global.level?.gameMode?.chatMenu.addChatEntry(response);
	}
}
