using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCRCEnter : RPC
{
	public RPCRCEnter()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		Player player = Global.level.getPlayerById(playerId);
		if (player == null)
		{
			return;
		}
		ushort oldRcNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		int neutralId = arguments[3];
		if (player.ownedByLocalPlayer && player.character != null)
		{
			RideChaser oldRc = Global.level.getActorByNetId(oldRcNetId) as RideChaser;
			Point pos = player.character.pos;
			float oldRcHealth = oldRc.health;
			if (oldRc != null)
			{
				pos = oldRc.pos;
				oldRc.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			RideChaser rideChaser = new RideChaser(player, pos, neutralId, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
			rideChaser.health = oldRcHealth;
			rideChaser.putCharInRideChaser(player.character);
		}
	}

	public void sendRpc(int playerId, ushort? oldRaNetId, int neutralId)
	{
		if (oldRaNetId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(oldRaNetId.Value);
			Global.serverClient?.rpc(this, (byte)playerId, netIdBytes[0], netIdBytes[1], (byte)neutralId);
		}
	}
}
