
namespace MMXOnline;

public class CurseBulletProj : Projectile
{
	public CurseBulletProj(Weapon weapon, Point pos, int chargeLevel, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, 1, 300f, 2f, player, "cursebullet_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{ 
		fadeSprite = "cursebullet_proj_fade";
		projId = 401;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.4f;
		reflectable = true;
		if (chargeLevel == 2)
		{
			damager.damage = 3f;
			damager.flinch = 13;
			speed *= 1.5f;
			maxTime /= 1.5f;
			xScale = 1f;
			yScale = 1f;
		}
		if (chargeLevel >= 3)
		{
			damager.damage = 4f;
			damager.flinch = 26;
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
