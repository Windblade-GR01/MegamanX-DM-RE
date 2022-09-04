namespace MMXOnline;

public class LargeAmmoPickup : Pickup
{
	public LargeAmmoPickup(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(owner, pos, "pickup_ammo_large", netId, ownedByLocalPlayer, NetActorCreateId.LargeAmmo, sendRpc)
	{
		healAmount = 16f;
		pickupType = PickupType.Ammo;
	}
}
