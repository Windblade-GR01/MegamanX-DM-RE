using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSpawnCharacter : RPC
{
	public RPCSpawnCharacter()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		float x = BitConverter.ToSingle(new byte[4]
		{
			arguments[0],
			arguments[1],
			arguments[2],
			arguments[3]
		}, 0);
		float y = BitConverter.ToSingle(new byte[4]
		{
			arguments[4],
			arguments[5],
			arguments[6],
			arguments[7]
		}, 0);
		int xDir = arguments[8] - 128;
		int playerId = arguments[9];
		ushort charNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[10],
			arguments[11]
		}, 0);
		Player player = Global.level.getPlayerById(playerId);
		if (player != null)
		{
			player.spawnCharAtPoint(new Point(x, y), xDir, charNetId, sendRpc: false);
		}
		else
		{
			Global.level.backloggedSpawns.Add(new BackloggedSpawns(playerId, new Point(x, y), xDir, charNetId));
		}
	}

	public void sendRpc(Point spawnPos, int xDir, int playerId, ushort charNetId)
	{
		if (Global.serverClient != null)
		{
			byte[] xBytes = BitConverter.GetBytes(spawnPos.x);
			byte[] yBytes = BitConverter.GetBytes(spawnPos.y);
			byte[] netProjIdByte = BitConverter.GetBytes(charNetId);
			Global.serverClient.rpc(this, xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], (byte)(xDir + 128), (byte)playerId, netProjIdByte[0], netProjIdByte[1]);
		}
	}
}
