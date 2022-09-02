using System.Linq;
using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class RPCStartLevel : RPC
{
	public RPCStartLevel()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string message)
	{
		RPCStartLevelJson rpcStartLevelJson = JsonConvert.DeserializeObject<RPCStartLevelJson>(message);
		if (!rpcStartLevelJson.server.players.Any((ServerPlayer p) => p.id == Global.serverClient.serverPlayer.id))
		{
			Global.serverClient.disconnect("Host recreated before client could reconnect");
			Global.serverClient = null;
			Menu.change(new ErrorMenu(new string[2] { "Could not reconnect in time.", "Please rejoin the server manually." }, new JoinMenu(isLAN: false)));
		}
		else
		{
			Global.level.startLevel(rpcStartLevelJson.server, joinedLate: false);
		}
	}
}
