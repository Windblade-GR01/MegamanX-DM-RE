namespace MMXOnline;

public class FakeZeroWeapon : MaverickWeapon
{
	public FakeZeroWeapon(Player player)
		: base(player)
	{
		index = 53;
		weaponSlotIndex = 83;
		displayName = "Fake Zero";
	}
}
