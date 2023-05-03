namespace MMXOnline;

public class RevolverBarrelProj : Projectile
{
	public RevolverBarrelProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 600f, 1, player, "revolverbarrel_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "axl_bullet_fade";
		projId = 197;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.22f;
		reflectable = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}
}
