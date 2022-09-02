using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncTeamScores : RPC
{
	public RPCSyncTeamScores()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		byte redScore = arguments[0];
		byte blueScore = arguments[1];
		if (Global.level?.gameMode != null)
		{
			Global.level.gameMode.redPoints = redScore;
			Global.level.gameMode.bluePoints = blueScore;
		}
	}
}
