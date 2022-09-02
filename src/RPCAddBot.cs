using Lidgren.Network;

namespace MMXOnline;

public class RPCAddBot : RPC
{
	public RPCAddBot()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isServerMessage = true;
	}

	public void sendRpc(int charNum, int team)
	{
		if (charNum == -1)
		{
			charNum = 255;
		}
		if (team == -1)
		{
			team = 255;
		}
		Global.serverClient?.rpc(this, (byte)charNum, (byte)team);
	}
}
