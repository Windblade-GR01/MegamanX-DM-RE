namespace MMXOnline;

public class SmallAmmoPickup : Pickup
{
	public SmallAmmoPickup(Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base(pos, "pickup_ammo_small", netId, ownedByLocalPlayer)
	{
		healAmount = 8f;
		pickupType = PickupType.Ammo;
		spawnPickupRpc(PickupTypeRpc.SmallAmmo);
	}
}
