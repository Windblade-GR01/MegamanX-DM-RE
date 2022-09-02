using Lidgren.Network;

namespace MMXOnline;

public class RPCJoinLateResponse : RPC
{
	public RPCJoinLateResponse()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		JoinLateResponseModel joinLateResponseModel = null;
		try
		{
			joinLateResponseModel = Helpers.deserialize<JoinLateResponseModel>(arguments);
		}
		catch
		{
			throw;
		}
		if (Global.serverClient.serverPlayer.id == joinLateResponseModel.newPlayer.id)
		{
			Global.level.joinedLateSyncPlayers(joinLateResponseModel.players);
			Global.level.joinedLateSyncControlPoints(joinLateResponseModel.controlPoints);
			Global.level.joinedLateSyncMagnetMines(joinLateResponseModel.magnetMines);
			Global.level.joinedLateSyncTurrets(joinLateResponseModel.turrets);
		}
		else
		{
			Global.level.addPlayer(joinLateResponseModel.newPlayer, joinedLate: true);
		}
	}
}
