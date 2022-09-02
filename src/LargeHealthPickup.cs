namespace MMXOnline;

public class LargeHealthPickup : Pickup
{
	public LargeHealthPickup(Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base(pos, "pickup_health_large", netId, ownedByLocalPlayer)
	{
		healAmount = 8f;
		pickupType = PickupType.Health;
		spawnPickupRpc(PickupTypeRpc.LargeHealth);
	}
}
