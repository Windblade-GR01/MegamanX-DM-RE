using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCAddDamageText : RPC
{
	public RPCAddDamageText()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netId = BitConverter.ToUInt16(arguments, 0);
		ushort damage = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		int attackerId = arguments[4];
		if (Global.level?.mainPlayer != null && Global.level.mainPlayer.id == attackerId)
		{
			Actor actor = Global.level.getActorByNetId(netId);
			if (actor != null)
			{
				float floatDamage = (float)(int)damage / 10f;
				actor.addDamageText(floatDamage);
			}
		}
	}

	public void sendRpc(int attackerId, ushort? netId, float damage)
	{
		if (netId.HasValue && Global.serverClient != null)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
			byte[] damageBytes = BitConverter.GetBytes((short)MathF.Round(damage * 10f));
			Global.serverClient?.rpc(this, netIdBytes[0], netIdBytes[1], damageBytes[0], damageBytes[1], (byte)attackerId);
		}
	}
}
