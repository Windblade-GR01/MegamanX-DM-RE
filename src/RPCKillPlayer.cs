using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCKillPlayer : RPC
{
	public RPCKillPlayer()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int hasOwnerId = arguments[0];
		int killerId = arguments[1];
		int assisterId = arguments[2];
		ushort victimId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[3],
			arguments[4]
		}, 0);
		int? weaponIndex = null;
		ushort? projId = null;
		if (arguments.Length >= 6)
		{
			weaponIndex = arguments[5];
		}
		if (arguments.Length >= 7)
		{
			projId = BitConverter.ToUInt16(new byte[2]
			{
				arguments[6],
				arguments[7]
			}, 0);
		}
		Player playerById = Global.level.getPlayerById(victimId);
		Player killer = ((hasOwnerId == 0) ? null : Global.level.getPlayerById(killerId));
		Player assister = ((hasOwnerId == 0) ? null : Global.level.getPlayerById(assisterId));
		if (assister == killer)
		{
			assister = null;
		}
		playerById?.lastCharacter?.killPlayer(killer, assister, weaponIndex, projId);
	}
}
