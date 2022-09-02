using Lidgren.Network;

namespace MMXOnline;

public class RPCSwitchCharacter : RPC
{
	public RPCSwitchCharacter()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		int charNum = arguments[1];
		Player player = Global.level.getPlayerById(playerId);
		if (player != null)
		{
			player.newCharNum = charNum;
		}
	}
}
