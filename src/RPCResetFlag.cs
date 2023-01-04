using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCResetFlag : RPC
{
	public RPCResetFlag()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		if (!Global.isHost)
		{
			Level level = Global.level;
			if (level == null || level.redFlag?.ownedByLocalPlayer != true)
			{
				Level level2 = Global.level;
				if (level2 == null || level2.blueFlag?.ownedByLocalPlayer != true)
				{
					return;
				}
			}
			Logger.logException(new Exception("A non-host owned the flags. Removing ownership"), isServer: false);
			Global.level.redFlag.ownedByLocalPlayer = false;
			Global.level.redFlag.frameSpeed = 0f;
			Global.level.blueFlag.ownedByLocalPlayer = false;
			Global.level.blueFlag.frameSpeed = 0f;
		}
		else
		{
			Global.level?.resetFlags();
		}
	}

	public void sendRpc()
	{
		Global.serverClient?.rpc(RPC.resetFlags);
	}
}
