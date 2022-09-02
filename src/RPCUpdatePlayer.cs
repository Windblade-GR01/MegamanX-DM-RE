using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCUpdatePlayer : RPC
{
	public RPCUpdatePlayer()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isServerMessage = true;
	}

	public void sendRpc(int playerId, int kills, int deaths)
	{
		byte[] killsBytes = BitConverter.GetBytes((ushort)kills);
		byte[] deathBytes = BitConverter.GetBytes((ushort)deaths);
		Global.serverClient?.rpc(this, (byte)playerId, killsBytes[0], killsBytes[1], deathBytes[0], deathBytes[1]);
	}
}
