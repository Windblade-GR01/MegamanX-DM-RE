namespace MMXOnline;

public class VileMK2StunShot : Weapon
{
	public VileMK2StunShot()
	{
		rateOfFire = 0.75f;
		index = 105;
		killFeedIndex = 67;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		new StunShotProj(this, pos, xDir, 0, player, netProjId);
	}
}
