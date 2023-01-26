namespace MMXOnline;

public class CopyShotProj : Projectile
{
	public CopyShotProj(Weapon weapon, Point pos, int chargeLevel, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, 1, 250f, 2f, player, "axl_bullet_charged", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 200;
		xScale = 0.75f;
		yScale = 0.75f;
		reflectable = true;
		maxTime = 0.5f;
		if (player != null && player.character?.isWhiteAxl() == true) {
			damager.flinch = 1;
		}
		if (chargeLevel == 0)
		{
			damager.damage = 1f;
			speed *= 0.75f;
			xScale = 0.5f;
			yScale = 0.5f;
		}
		if (chargeLevel == 2)
		{
			damager.damage = 3f;
			speed *= 1.5f;
			maxTime /= 1.5f;
			xScale = 1f;
			yScale = 1f;
		}
		if (chargeLevel >= 3)
		{
			damager.damage = 4f;
			speed *= 2f;
			maxTime /= 2f;
			xScale = 1.25f;
			yScale = 1.25f;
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
