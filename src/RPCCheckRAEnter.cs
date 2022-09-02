using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCheckRAEnter : RPC
{
	public RPCCheckRAEnter()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		ushort raNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		int neutralId = arguments[3];
		int raNum = arguments[4];
		Player player = Global.level.getPlayerById(playerId);
		if (player != null && Global.level.getActorByNetId(raNetId) is RideArmor ra && ra.isNeutral && ra.ownedByLocalPlayer && !ra.claimed && ra.character == null)
		{
			ra.claimed = true;
			RPC.raEnter.sendRpc(player.id, ra.netId, neutralId, raNum);
		}
	}

	public void sendRpc(int playerId, ushort? raNetId, int? neutralId, int raNum)
	{
		if (raNetId.HasValue && neutralId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(raNetId.Value);
			Global.serverClient?.rpc(this, (byte)playerId, netIdBytes[0], netIdBytes[1], (byte)neutralId.Value, (byte)raNum);
		}
	}
}
