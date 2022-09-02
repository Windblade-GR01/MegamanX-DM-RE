using System.Linq;
using Lidgren.Network;

namespace MMXOnline;

public class RPCPeriodicServerSync : RPC
{
	public RPCPeriodicServerSync()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		PeriodicServerSyncModel syncModel = Helpers.deserialize<PeriodicServerSyncModel>(arguments);
		if (syncModel.players == null)
		{
			return;
		}
		if (!Global.level.started)
		{
			if (!(Menu.mainMenu is WaitMenu waitMenu))
			{
				return;
			}
			{
				foreach (ServerPlayer player3 in waitMenu.server.players)
				{
					ServerPlayer updatePlayer = syncModel.players.Find((ServerPlayer p) => p.id == player3.id);
					if (updatePlayer != null)
					{
						player3.isSpectator = updatePlayer.isSpectator;
					}
				}
				return;
			}
		}
		foreach (ServerPlayer serverPlayer in syncModel.players)
		{
			Player player = Global.level.getPlayerById(serverPlayer.id);
			if (player != null)
			{
				player.syncFromServerPlayer(serverPlayer);
			}
			else
			{
				Global.level.addPlayer(serverPlayer, serverPlayer.joinedLate);
			}
		}
		foreach (Player player2 in Global.level.players.ToList())
		{
			if (!syncModel.players.Any((ServerPlayer sp) => sp.id == player2.id))
			{
				Global.level.removePlayer(player2);
			}
		}
	}
}
