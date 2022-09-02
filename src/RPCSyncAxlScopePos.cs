using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncAxlScopePos : RPC
{
	public RPCSyncAxlScopePos()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character != null)
		{
			bool isZooming = arguments[1] == 1;
			player.character.isNonOwnerZoom = isZooming;
			short sxPos = BitConverter.ToInt16(new byte[2]
			{
				arguments[2],
				arguments[3]
			}, 0);
			short syPos = BitConverter.ToInt16(new byte[2]
			{
				arguments[4],
				arguments[5]
			}, 0);
			short exPos = BitConverter.ToInt16(new byte[2]
			{
				arguments[6],
				arguments[7]
			}, 0);
			short eyPos = BitConverter.ToInt16(new byte[2]
			{
				arguments[8],
				arguments[9]
			}, 0);
			player.character.nonOwnerScopeStartPos = new Point(sxPos, syPos);
			player.character.netNonOwnerScopeEndPos = new Point(exPos, eyPos);
		}
	}

	public void sendRpc(int playerId, bool isZooming, Point startScopePos, Point endScopePos)
	{
		byte[] sxBytes = BitConverter.GetBytes((short)MathF.Round(startScopePos.x));
		byte[] syBytes = BitConverter.GetBytes((short)MathF.Round(startScopePos.y));
		byte[] exBytes = BitConverter.GetBytes((short)MathF.Round(endScopePos.x));
		byte[] eyBytes = BitConverter.GetBytes((short)MathF.Round(endScopePos.y));
		Global.serverClient?.rpc(this, (byte)playerId, (byte)(isZooming ? 1 : 0), sxBytes[0], sxBytes[1], syBytes[0], syBytes[1], exBytes[0], exBytes[1], eyBytes[0], eyBytes[1]);
	}
}
