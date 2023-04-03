namespace MMXOnline;

public class AxlBulletProj : Projectile
{
	public AxlBulletProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, 1, 600f, 1f, player, "axl_bullet", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "axl_bullet_fade";
		projId = 194;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.22f;
		reflectable = true;
		reflectableByFlameBurner = true;
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}
}
