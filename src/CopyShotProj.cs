namespace MMXOnline;

public class CopyShotProj : Projectile
{
	public CopyShotProj(Weapon weapon, Point pos, int chargeLevel, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, 1, 250f, 1f, player, "axl_bullet_charged", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 200;
		xScale = 0.5f;
		yScale = 0.5f;
		reflectable = true;
		maxTime = 0.5f;

		
		if (chargeLevel == 1) {
			damager.damage = 2f;
			xScale = 0.75f;
			yScale = 0.75f;
		}
		if (chargeLevel == 2)
		{
			damager.damage = 2f;
			speed *= 1.25f;
			maxTime /= 1.25f;
			xScale = 1f;
			yScale = 1f;
		}
		if (chargeLevel == 3)
		{
			damager.damage = 3f;
			speed *= 1.5f;
			maxTime /= 1.5f;
			xScale = 1.25f;
			yScale = 1.25f;
		}
		if (chargeLevel == 4)
		{
			damager.damage = 4f;
			speed *= 1.75f;
			maxTime /= 1.75f;
			xScale = 1.5f;
			yScale = 1.5f;
		}
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}
}
