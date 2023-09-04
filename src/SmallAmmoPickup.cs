namespace MMXOnline;

public class SmallAmmoPickup : Pickup
{
	public SmallAmmoPickup(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(owner, pos, "pickup_ammo_small", netId, ownedByLocalPlayer, NetActorCreateId.SmallAmmo, sendRpc)
	{
		healAmount = 25f;
		pickupType = PickupType.Ammo;
	}
}
