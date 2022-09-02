using Lidgren.Network;

namespace MMXOnline;

public class RPCPeriodicHostSync : RPC
{
	public RPCPeriodicHostSync()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		if (Global.level?.gameMode != null)
		{
			PeriodicHostSyncModel syncModel = Helpers.deserialize<PeriodicHostSyncModel>(arguments);
			if (syncModel.matchOverResponse != null)
			{
				Global.level.gameMode.matchOverRpc(syncModel.matchOverResponse);
			}
			Global.level.gameMode.bluePoints = syncModel.bluePoints;
			Global.level.gameMode.redPoints = syncModel.redPoints;
			Global.level.syncCrackedWalls(syncModel.crackedWallBytes);
			Global.level.gameMode.virusStarted = syncModel.virusStarted;
			Global.level.gameMode.safeZoneSpawnIndex = syncModel.safeZoneSpawnIndex;
		}
	}

	public void sendRpc()
	{
		byte[] bytes = Helpers.serialize(new PeriodicHostSyncModel
		{
			matchOverResponse = Global.level.gameMode.matchOverResponse,
			bluePoints = Global.level.gameMode.bluePoints,
			redPoints = Global.level.gameMode.redPoints,
			crackedWallBytes = Global.level.getCrackedWallBytes(),
			virusStarted = Global.level.gameMode.virusStarted,
			safeZoneSpawnIndex = Global.level.gameMode.safeZoneSpawnIndex
		});
		Global.serverClient?.rpc(this, bytes);
	}
}
