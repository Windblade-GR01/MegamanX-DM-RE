namespace MMXOnline;

public class MechaniloidWeapon : Weapon
{
	public MechaniloidType mechaniloidType;

	public ProjIds projId;

	public MechaniloidWeapon(Player player, MechaniloidType mechaniloidType)
	{
		weaponSlotIndex = (int)(105 + mechaniloidType);
		this.mechaniloidType = mechaniloidType;
		index = 186;
		projId = ProjIds.Sigma2BirdProj;
		float damage = 3f;
		if (mechaniloidType == MechaniloidType.Bird)
		{
			damage = 6f;
		}
		damager = new Damager(player, damage, 26, 1f);
		killFeedIndex = (int)(137 + mechaniloidType);
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (mechaniloidType == MechaniloidType.Tank)
		{
			return 3f;
		}
		if (mechaniloidType == MechaniloidType.Hopper)
		{
			return 2f;
		}
		if (mechaniloidType == MechaniloidType.Fish)
		{
			return 2f;
		}
		_ = mechaniloidType;
		_ = 2;
		return 1f;
	}
}
