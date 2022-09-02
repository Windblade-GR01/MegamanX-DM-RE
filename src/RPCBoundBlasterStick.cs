using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCBoundBlasterStick : RPC
{
	public RPCBoundBlasterStick()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort beaconNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		ushort stuckActorNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		short xPos = BitConverter.ToInt16(new byte[2]
		{
			arguments[4],
			arguments[5]
		}, 0);
		short yPos = BitConverter.ToInt16(new byte[2]
		{
			arguments[6],
			arguments[7]
		}, 0);
		BoundBlasterAltProj beaconActor = Global.level.getActorByNetId(beaconNetId) as BoundBlasterAltProj;
		Actor stuckActor = Global.level.getActorByNetId(stuckActorNetId);
		if (beaconActor != null && stuckActor != null)
		{
			beaconActor.isActorStuck = true;
			beaconActor.stuckActor = stuckActor;
			beaconActor.stopSyncingNetPos = true;
			beaconActor.changePos(new Point(xPos, yPos));
		}
	}

	public void sendRpc(ushort? beaconNetId, ushort? stuckActorNetId, Point hitPos)
	{
		if (beaconNetId.HasValue && stuckActorNetId.HasValue)
		{
			byte[] beaconNetIdBytes = BitConverter.GetBytes(beaconNetId.Value);
			byte[] stuckActorNetIdBytes = BitConverter.GetBytes(stuckActorNetId.Value);
			byte[] sxBytes = BitConverter.GetBytes((short)MathF.Round(hitPos.x));
			byte[] syBytes = BitConverter.GetBytes((short)MathF.Round(hitPos.y));
			Global.serverClient?.rpc(this, beaconNetIdBytes[0], beaconNetIdBytes[1], stuckActorNetIdBytes[0], stuckActorNetIdBytes[1], sxBytes[0], sxBytes[1], syBytes[0], syBytes[1]);
		}
	}
}
