using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCAxlDisguise : RPC
{
	public RPCAxlDisguise()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string json)
	{
		RPCAxlDisguiseJson rpcAxlDisguiseJson = JsonConvert.DeserializeObject<RPCAxlDisguiseJson>(json);
		Player player = Global.level.getPlayerById(rpcAxlDisguiseJson.playerId);
		if (player != null)
		{
			if (string.IsNullOrEmpty(rpcAxlDisguiseJson.targetName))
			{
				player.disguise = null;
			}
			else
			{
				player.disguise = new Disguise(rpcAxlDisguiseJson.targetName);
			}
		}
	}
}
