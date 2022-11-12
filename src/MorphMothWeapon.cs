namespace MMXOnline;

public class MorphMothWeapon : MaverickWeapon
{
	public MorphMothWeapon(Player player)
		: base(player)
	{
		index = 49;
		weaponSlotIndex = 79;
		displayName = "Morph Moth";
	}

	public override void update()
	{
		base.update();
		if (!isMoth)
		{
			weaponSlotIndex = 109;
		}
		else
		{
			weaponSlotIndex = 79;
		}
	}
}
