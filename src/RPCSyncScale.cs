using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncScale : RPC
{
	public RPCSyncScale()
	{
		netDeliveryMethod = NetDeliveryMethod.Unreliable;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		});
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null)
		{
			float xScale = (float)(int)arguments[2] / 20f;
			float yScale = (float)(int)arguments[3] / 20f;
			actor.xScale = xScale;
			actor.yScale = yScale;
		}
	}

	public void sendRpc(ushort? netId, float xScale, float yScale)
	{
		if (netId.HasValue)
		{
			byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
			Global.serverClient?.rpc(this, netIdBytes[0], netIdBytes[1], (byte)(int)(xScale * 20f), (byte)(int)(yScale * 20f));
		}
	}
}
