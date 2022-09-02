using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCSpawnPickup : RPC
{
	public RPCSpawnPickup()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		PickupTypeRpc pickupType = (PickupTypeRpc)arguments[0];
		float xPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[1],
			arguments[2],
			arguments[3],
			arguments[4]
		}, 0);
		float yPos = BitConverter.ToSingle(new byte[4]
		{
			arguments[5],
			arguments[6],
			arguments[7],
			arguments[8]
		}, 0);
		ushort netProjId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[9],
			arguments[10]
		}, 0);
		Point pos = new Point(xPos, yPos);
		switch (pickupType)
		{
		case PickupTypeRpc.LargeHealth:
			new LargeHealthPickup(pos, netProjId, ownedByLocalPlayer: false);
			break;
		case PickupTypeRpc.SmallHealth:
			new SmallHealthPickup(pos, netProjId, ownedByLocalPlayer: false);
			break;
		case PickupTypeRpc.LargeAmmo:
			new LargeAmmoPickup(pos, netProjId, ownedByLocalPlayer: false);
			break;
		case PickupTypeRpc.SmallAmmo:
			new SmallAmmoPickup(pos, netProjId, ownedByLocalPlayer: false);
			break;
		}
	}
}
