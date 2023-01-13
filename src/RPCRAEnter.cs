using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCRAEnter : RPC
{
	public RPCRAEnter()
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
		ushort oldRaNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		int neutralId = arguments[3];
		int raNum = arguments[4];
		if (player.ownedByLocalPlayer && player.character != null)
		{
			RideArmor oldRa = Global.level.getActorByNetId(oldRaNetId) as RideArmor;
			Point pos = player.character.pos;
			float oldRaHealth = oldRa.health;
			if (oldRa != null)
			{
				pos = oldRa.pos;
				oldRa.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			}
			RideArmor rideArmor = new RideArmor(player, pos, raNum, neutralId, player.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
			rideArmor.health = oldRaHealth;
			rideArmor.putCharInRideArmor(player.character);
		}
	}

	public void sendRpc(int playerId, ushort? oldRaNetId, int neutralId, int raNum)
	{
		if (oldRaNetId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(oldRaNetId.Value);
			Global.serverClient?.rpc(this, (byte)playerId, netIdBytes[0], netIdBytes[1], (byte)neutralId, (byte)raNum);
		}
	}
}
