using Lidgren.Network;

namespace MMXOnline;

public class RPCSwitchTeam : RPC
{
	public const string prefix = "changeteam:";

	public RPCSwitchTeam()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
		isString = true;
	}

	public override void invoke(string message)
	{
		if (Global.level != null)
		{
			getMessageParts(message, out var playerId, out var alliance);
			Player player = Global.level.getPlayerById(playerId);
			if (player != null)
			{
				player.newAlliance = alliance;
			}
		}
	}

	public static string getSendMessage(int playerId, int alliance)
	{
		return "changeteam:" + playerId + ":" + alliance;
	}

	public static void getMessageParts(string message, out int playerId, out int alliance)
	{
		string[] pieces = message.RemovePrefix("changeteam:").Split(':');
		playerId = int.Parse(pieces[0]);
		alliance = int.Parse(pieces[1]);
	}
}
