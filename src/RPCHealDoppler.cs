using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCHealDoppler : RPC
{
	public RPCHealDoppler()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		float damage = BitConverter.ToSingle(new byte[4]
		{
			arguments[2],
			arguments[3],
			arguments[4],
			arguments[5]
		}, 0);
		int attackerPlayerId = arguments[6];
		Player player = Global.level.getPlayerById(attackerPlayerId);
		if (Global.level.getActorByNetId(netId) is DrDoppler drDoppler)
		{
			drDoppler.healDrDoppler(player, damage);
		}
	}

	public void sendRpc(DrDoppler drDoppler, float damage, Player attacker)
	{
		if (drDoppler.netId.HasValue && Global.serverClient != null)
		{
			byte[] netIdBytes = BitConverter.GetBytes(drDoppler.netId.Value);
			byte[] damageBytes = BitConverter.GetBytes(damage);
			Global.serverClient.rpc(RPC.healDoppler, netIdBytes[0], netIdBytes[1], damageBytes[0], damageBytes[1], damageBytes[2], damageBytes[3], (byte)attacker.id);
		}
	}
}
