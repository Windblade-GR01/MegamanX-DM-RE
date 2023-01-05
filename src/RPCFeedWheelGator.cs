using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCFeedWheelGator : RPC 
{
	public RPCFeedWheelGator()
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
		if (Global.level.getActorByNetId(netId) is WheelGator wheelGator)
		{
			wheelGator.feedWheelGator(damage);
		}
	}

	public void sendRpc(WheelGator wheelGator, float damage)
	{
		if (wheelGator != null && wheelGator.netId.HasValue && Global.serverClient != null)
		{
			byte[] netIdBytes = BitConverter.GetBytes(wheelGator.netId.Value);
			byte[] damageBytes = BitConverter.GetBytes(damage);
			//Global.serverClient.rpc(RPC.feedWheelGator, netIdBytes[0], netIdBytes[1], damageBytes[0], damageBytes[1], damageBytes[2], damageBytes[3]);
			RPC.hdmCustomRPC.sendRpc(0, new Byte[] { netIdBytes[0], netIdBytes[1], damageBytes[0], damageBytes[1], damageBytes[2], damageBytes[3] });
		}
	}
}