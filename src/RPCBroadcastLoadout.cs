using Lidgren.Network;

namespace MMXOnline;

public class RPCBroadcastLoadout : RPC
{
	public RPCBroadcastLoadout()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		LoadoutData loadout = Helpers.deserialize<LoadoutData>(arguments);
		Player player = Global.level?.getPlayerById(loadout.playerId);
		if (player != null)
		{
			player.loadout = loadout;
			player.configureStaticWeapons();
		}
	}

	public void sendRpc(Player player)
	{
		byte[] loadoutBytes = Helpers.serialize(player.loadout);
		Global.serverClient?.rpc(this, loadoutBytes);
	}
}
