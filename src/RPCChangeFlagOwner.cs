using Lidgren.Network;

namespace MMXOnline;

public class RPCChangeFlagOwner : RPC
{
	public RPCChangeFlagOwner()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		byte num = arguments[0];
		int? playerId = null;
		Flag flag = ((num == 1) ? Global.level.redFlag : Global.level.blueFlag);
		if (arguments.Length >= 2)
		{
			playerId = arguments[1];
		}
		if (playerId.HasValue)
		{
			Player player2 = Global.level.getPlayerById(playerId.Value);
			if (player2?.character != null)
			{
				player2.character.onFlagPickup(flag);
			}
			return;
		}
		foreach (Player player in Global.level.players)
		{
			if (player?.character != null && player.character.flag == flag)
			{
				player.character.flag = null;
			}
		}
	}
}
