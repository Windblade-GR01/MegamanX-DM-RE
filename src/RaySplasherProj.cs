namespace MMXOnline;

public class RaySplasherProj : Projectile
{
	public RaySplasherProj(Weapon weapon, Point pos, int xDir, int spriteType, int dirType, bool isTurret, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 600f, 1f, player, "raysplasher_proj", 0, 0.145f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.25f;
		reflectableByFlameBurner = true;
		projId = 62;
		if (isTurret)
		{
			projId = 63;
			//damager.hitCooldown = 0f;
		}
		reflectable = true;
		base.frameIndex = spriteType;
		base.frameSpeed = 0f;
		fadeSprite = "raysplasher_fade";
		if (dirType == 0)
		{
			vel = new Point(600 * xDir, -150f);
		}
		if (dirType == 1)
		{
			vel = new Point(600 * xDir, 150f);
		}
		if (dirType == 2)
		{
			vel = new Point(600 * xDir, 0f);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
