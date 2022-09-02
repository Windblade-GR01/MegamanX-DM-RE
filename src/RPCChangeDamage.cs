using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCChangeDamage : RPC
{
	public RPCChangeDamage()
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
		int flinch = arguments[6];
		Projectile proj = Global.level.getActorByNetId(netId) as Projectile;
		if (proj?.damager != null)
		{
			proj.damager.damage = damage;
			proj.damager.flinch = flinch;
		}
	}

	public void sendRpc(ushort netId, float damage, int flinch)
	{
		if (Global.serverClient != null)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId);
			byte[] damageBytes = BitConverter.GetBytes(damage);
			Global.serverClient.rpc(RPC.changeDamage, netIdBytes[0], netIdBytes[1], damageBytes[0], damageBytes[1], damageBytes[2], damageBytes[3], (byte)flinch);
		}
	}
}
