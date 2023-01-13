using System;
using System.Collections.Generic;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCreditPlayerKillVehicle : RPC
{
	public RPCCreditPlayerKillVehicle()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int killerId = arguments[0];
		int assisterId = arguments[1];
		ushort victimNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		});
		int? weaponIndex = null;
		if (arguments.Length >= 5)
		{
			weaponIndex = arguments[4];
		}
		Player killer = Global.level.getPlayerById(killerId);
		Player assister = Global.level.getPlayerById(assisterId);
		Actor victim = Global.level.getActorByNetId(victimNetId);
		if (victim is RideArmor ra)
		{
			//ra.creditKill(killer, assister, weaponIndex);
		}
		else if (victim is RideChaser rc)
		{
			rc.creditKill(killer, assister, weaponIndex);
		}
	}

	public void sendRpc(Player killer, Player assister, Actor victim, int? weaponIndex)
	{
		if (killer != null && victim != null && victim.netId.HasValue)
		{
			byte assisterId = ((assister == null) ? byte.MaxValue : ((byte)assister.id));
			byte[] victimBytes = BitConverter.GetBytes(victim.netId.Value);
			List<byte> bytesToAdd = new List<byte>
			{
				(byte)killer.id,
				assisterId,
				victimBytes[0],
				victimBytes[1]
			};
			if (weaponIndex.HasValue)
			{
				bytesToAdd.Add((byte)weaponIndex.Value);
			}
			if (Global.serverClient != null)
			{
				Global.serverClient.rpc(RPC.creditPlayerKillVehicle, bytesToAdd.ToArray());
			}
		}
	}
}
