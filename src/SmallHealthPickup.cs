namespace MMXOnline;

public class SmallHealthPickup : Pickup
{
	public SmallHealthPickup(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(owner, pos, "pickup_health_small", netId, ownedByLocalPlayer, NetActorCreateId.SmallHealth, sendRpc)
	{
		healAmount = 4f;
		pickupType = PickupType.Health;
	}
}
