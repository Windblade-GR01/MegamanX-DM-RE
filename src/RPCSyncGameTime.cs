using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncGameTime : RPC
{
	public RPCSyncGameTime()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		if (Global.level?.gameMode != null)
		{
			int time = BitConverter.ToUInt16(new byte[2]
			{
				arguments[0],
				arguments[1]
			}, 0);
			Global.level.gameMode.remainingTime = time;
			if (Global.level.gameMode.remainingTime.Value <= 10f && Global.level.gameMode.remainingTime.Value > 0f)
			{
				Global.playSound("tick");
			}
			if (arguments.Length >= 4)
			{
				int elimTime = BitConverter.ToUInt16(new byte[2]
				{
					arguments[2],
					arguments[3]
				}, 0);
				Global.level.gameMode.eliminationTime = elimTime;
				Global.level.gameMode.localElimTimeInc = 0f;
			}
		}
	}
}
