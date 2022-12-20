using Lidgren.Network;

namespace MMXOnline;

public class RPCSetHyperZeroTime : RPC
{
	public RPCSetHyperZeroTime()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		int time = arguments[1];
		int type = arguments[2];
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character != null)
		{
			if (type == 0)
			{
				player.character.blackZeroTime = time;
			}
			if (type == 1)
			{
				player.character.whiteAxlTime = time;
			}
			if (type == 2)
			{
				player.character.awakenedZeroTime = time;
			}

			if (type == 3) {
				player.character.stealthAxlTime = time;
			}
		}
	}

	public void sendRpc(int playerId, float time, int type)
	{
		Global.serverClient?.rpc(this, (byte)playerId, (byte)(int)time, (byte)type);
	}
}
