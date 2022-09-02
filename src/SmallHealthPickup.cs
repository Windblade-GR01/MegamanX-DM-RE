namespace MMXOnline;

public class SmallHealthPickup : Pickup
{
	public SmallHealthPickup(Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base(pos, "pickup_health_small", netId, ownedByLocalPlayer)
	{
		healAmount = 4f;
		pickupType = PickupType.Health;
		spawnPickupRpc(PickupTypeRpc.SmallHealth);
	}
}
