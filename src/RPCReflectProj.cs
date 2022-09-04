using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCReflectProj : RPC
{
	public RPCReflectProj()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort projNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		int playerId = arguments[2];
		int angle = arguments[3];
		Player reflecter = Global.level.getPlayerById(playerId);
		if (reflecter != null && Global.level.getActorByNetId(projNetId) is Projectile proj)
		{
			float floatAngle = angle * 2;
			proj.reflect2(reflecter, floatAngle);
		}
	}

	public void sendRpc(ushort? netId, int reflecterPlayerId, float angle)
	{
		if (netId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
			angle = Helpers.to360(angle);
			angle *= 0.5f;
			Global.serverClient?.rpc(RPC.reflectProj, netIdBytes[0], netIdBytes[1], (byte)reflecterPlayerId, (byte)(int)angle);
		}
	}
}
