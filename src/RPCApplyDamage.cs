using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCApplyDamage : RPC
{
	public RPCApplyDamage()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int ownerId = arguments[0];
		float damage = BitConverter.ToSingle(new byte[4]
		{
			arguments[1],
			arguments[2],
			arguments[3],
			arguments[4]
		}, 0);
		float hitCooldown = BitConverter.ToSingle(new byte[4]
		{
			arguments[5],
			arguments[6],
			arguments[7],
			arguments[8]
		}, 0);
		int flinch = arguments[9];
		ushort victimId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[10],
			arguments[11]
		}, 0);
		bool weakness = arguments[12] == 1;
		int weaponIndex = arguments[13];
		int weaponKillFeedIndex = arguments[14];
		ushort actorId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[15],
			arguments[16]
		}, 0);
		ushort projId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[17],
			arguments[18]
		}, 0);
		bool noFlinchPush = (arguments[19] == 1 ? true : false);
		Player player = Global.level.getPlayerById(ownerId);
		Actor victim = Global.level.getActorByNetId(victimId);
		Actor actor = ((actorId == 0) ? null : Global.level.getActorByNetId(actorId));
		if (player != null && victim != null)
		{
			Damager.applyDamage(
				player, damage, hitCooldown, flinch, victim,
				weakness, weaponIndex, weaponKillFeedIndex, actor,
				projId, sendRpc: false, noFlinchPush: noFlinchPush
			);
		}
	}

	public void sendRpc(byte[] byteArray)
	{
		Global.serverClient?.rpc(RPC.applyDamage, byteArray);
	}
}
