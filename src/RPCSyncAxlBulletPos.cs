using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncAxlBulletPos : RPC
{
	public RPCSyncAxlBulletPos()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		short xPos = BitConverter.ToInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		short yPos = BitConverter.ToInt16(new byte[2]
		{
			arguments[3],
			arguments[4]
		}, 0);
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character != null)
		{
			player.character.nonOwnerAxlBulletPos = new Point(xPos, yPos);
		}
	}

	public void sendRpc(int playerId, Point bulletPos)
	{
		byte[] xBytes = BitConverter.GetBytes((short)MathF.Round(bulletPos.x));
		byte[] yBytes = BitConverter.GetBytes((short)MathF.Round(bulletPos.y));
		Global.serverClient?.rpc(this, (byte)playerId, xBytes[0], xBytes[1], yBytes[0], yBytes[1]);
	}
}
