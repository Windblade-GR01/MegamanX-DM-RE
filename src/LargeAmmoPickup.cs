namespace MMXOnline;

public class LargeAmmoPickup : Pickup
{
	public LargeAmmoPickup(Point pos, ushort? netId, bool ownedByLocalPlayer)
		: base(pos, "pickup_ammo_large", netId, ownedByLocalPlayer)
	{
		healAmount = 16f;
		pickupType = PickupType.Ammo;
		spawnPickupRpc(PickupTypeRpc.LargeAmmo);
	}
}
