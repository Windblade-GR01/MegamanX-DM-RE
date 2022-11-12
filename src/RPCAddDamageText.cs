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
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		short damage = BitConverter.ToInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		int attackerId = arguments[4];
		if (Global.level?.mainPlayer == null || Global.level.mainPlayer.id != attackerId)
		{
			return;
		}
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null)
		{
			float floatDamage = (float)damage / 10f;
			actor.addDamageText(floatDamage);
			if (floatDamage < 0f)
			{
				Global.level.mainPlayer.creditHealing(0f - floatDamage);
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
