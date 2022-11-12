using Lidgren.Network;

namespace MMXOnline;

public class RPCPossess : RPC
{
	public RPCPossess()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int possesserPlayerId = arguments[0];
		int victimPlayerId = arguments[1];
		bool num = arguments[2] == 1;
		Player possesser = Global.level.getPlayerById(possesserPlayerId);
		Player victim = Global.level.getPlayerById(victimPlayerId);
		if (num)
		{
			victim?.unpossess();
		}
		else if (possesser != null)
		{
			victim?.startPossess(possesser);
		}
	}

	public void sendRpc(int possesserPlayerId, int victimPlayerId, bool isUnpossess)
	{
		Global.serverClient?.rpc(this, (byte)possesserPlayerId, (byte)victimPlayerId, (byte)(isUnpossess ? 1 : 0));
	}
}
