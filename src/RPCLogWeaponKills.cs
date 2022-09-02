using Lidgren.Network;

namespace MMXOnline;

public class RPCLogWeaponKills : RPC
{
	public RPCLogWeaponKills()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isServerMessage = true;
	}

	public void sendRpc()
	{
		Global.serverClient?.rpc(RPC.logWeaponKills);
	}
}
