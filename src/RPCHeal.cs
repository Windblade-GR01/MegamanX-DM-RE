using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCHeal : RPC
{
	public RPCHeal()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		ushort healNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		int healAmount = arguments[3];
		Actor actor = Global.level.getActorByNetId(healNetId);
		if (actor != null)
		{
			Player player = Global.level.getPlayerById(playerId);
			if (actor is IDamagable damagable && actor.ownedByLocalPlayer)
			{
				damagable.heal(player, healAmount, allowStacking: false, drawHealText: true);
			}
		}
	}

	public void sendRpc(Player player, ushort healNetId, int healAmount)
	{
		byte[] healNetIdBytes = BitConverter.GetBytes(healNetId);
		Global.serverClient?.rpc(this, (byte)player.id, healNetIdBytes[0], healNetIdBytes[1], (byte)healAmount);
	}
}
