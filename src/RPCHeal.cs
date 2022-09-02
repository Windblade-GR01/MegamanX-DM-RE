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
		ushort healNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		int healAmount = arguments[2];
		Actor actor = Global.level.getActorByNetId(healNetId);
		if (actor != null && actor is IDamagable damagable)
		{
			damagable.heal(healAmount, allowStacking: false);
		}
	}

	public void sendRpc(ushort healNetId, int healAmount)
	{
		byte[] healNetIdBytes = BitConverter.GetBytes(healNetId);
		Global.serverClient?.rpc(this, healNetIdBytes[0], healNetIdBytes[1], (byte)healAmount);
	}
}
