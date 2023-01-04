using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCheckRCEnter : RPC
{
	public RPCCheckRCEnter()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		ushort rcNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		int neutralId = arguments[3];
		Player player = Global.level.getPlayerById(playerId);
		if (player != null && Global.level.getActorByNetId(rcNetId) is RideChaser rc && rc.ownedByLocalPlayer && !rc.claimed && rc.character == null)
		{
			rc.claimed = true;
			RPC.rcEnter.sendRpc(player.id, rc.netId, neutralId);
		}
	}

	public void sendRpc(int playerId, ushort? rcNetId, int? neutralId)
	{
		if (rcNetId.HasValue && neutralId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(rcNetId.Value);
			Global.serverClient?.rpc(this, (byte)playerId, netIdBytes[0], netIdBytes[1], (byte)neutralId.Value);
		}
	}
}
