using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCShoot : RPC
{
	public RPCShoot(NetDeliveryMethod netDeliveryMethod)
	{
		base.netDeliveryMethod = netDeliveryMethod;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		int xPos = BitConverter.ToInt16(new byte[2]
		{
			arguments[1],
			arguments[2]
		}, 0);
		int yPos = BitConverter.ToInt16(new byte[2]
		{
			arguments[3],
			arguments[4]
		}, 0);
		int xDir = arguments[5] - 128;
		int chargeLevel = arguments[6];
		ushort projNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[7],
			arguments[8]
		}, 0);
		int weaponIndex = arguments[9];
		Global.level.getPlayerById(playerId)?.character?.shootRpc(new Point(xPos, yPos), weaponIndex, xDir, chargeLevel, projNetId, sendRpc: false);
	}
}
