using Lidgren.Network;

namespace MMXOnline;

public class RPCHostPromotion : RPC
{
	public RPCHostPromotion()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		Player player = Global.level.getPlayerById(playerId);
		if (player != null && !player.serverPlayer.isHost)
		{
			player.serverPlayer.isHost = true;
			player.promoteToHost();
		}
	}
}
