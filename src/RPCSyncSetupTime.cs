using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncSetupTime : RPC
{
	public RPCSyncSetupTime()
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
			Global.level.gameMode.setupTime = time;
			if (Global.level.gameMode.setupTime <= 0f)
			{
				Global.level.gameMode.setupTime = 0f;
				Global.level.gameMode.removeAllGates();
			}
		}
	}
}
