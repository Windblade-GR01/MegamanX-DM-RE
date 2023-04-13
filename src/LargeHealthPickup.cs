namespace MMXOnline;

public class LargeHealthPickup : Pickup
{
	public LargeHealthPickup(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(owner, pos, "pickup_health_large", netId, ownedByLocalPlayer, NetActorCreateId.LargeHealth, sendRpc)
	{
		healAmount = 6f;
		pickupType = PickupType.Health;
	}
}
