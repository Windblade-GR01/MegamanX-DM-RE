namespace MMXOnline;

public class WolfSigmaHandWeapon : Weapon
{
	public WolfSigmaHand hand;

	public WolfSigmaHandWeapon(Player player, WolfSigmaHand hand)
	{
		index = 144;
		damager = new Damager(player, 6f, 26, 1f);
		killFeedIndex = 105;
		weaponSlotIndex = 94;
		this.hand = hand;
		hand.weapon = this;
	}
}
