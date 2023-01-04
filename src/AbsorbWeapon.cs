namespace MMXOnline;

public class AbsorbWeapon : Weapon
{
	public Projectile absorbedProj;

	public AbsorbWeapon(Projectile otherProj)
	{
		index = 34;
		weaponSlotIndex = 118;
		killFeedIndex = 168;
		absorbedProj = otherProj;
	}
}
