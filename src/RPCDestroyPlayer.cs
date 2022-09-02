using Lidgren.Network;

namespace MMXOnline;

public class RPCDestroyPlayer : RPC
{
	public RPCDestroyPlayer()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableUnordered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		Global.level.getPlayerById(playerId)?.destroyCharacter();
	}
}
