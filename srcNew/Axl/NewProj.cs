namespace MMXOnline;

public class DoubleBulletProj : Projectile
{
	public DoubleBulletProj(
		Weapon weapon, Point pos, Player player, Point bulletDir,
		ushort netProjId, bool sendRpc = false
	) : base(
		weapon, pos, 1, 400f, 1f, player, "axl_bullet",
		0, 0f, netProjId, player.ownedByLocalPlayer
	) {
		fadeSprite = "axl_bullet_fade";
		projId = (int)NewProjIds.DoubleBullet;
		angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.33f;
		reflectable = true;
		destroyOnHitWall = true;
		if (sendRpc) {
			rpcCreateAngle(pos, player, netProjId, (int)System.MathF.Round(bulletDir.angle));
		}
	}
}
