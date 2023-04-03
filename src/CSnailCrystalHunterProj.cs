namespace MMXOnline;

public class CSnailCrystalHunterProj : Projectile
{
	public CSnailCrystalHunterProj(Weapon weapon, Point pos, int xDir, Point velDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "csnail_projectile", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 326;
		maxTime = 1.25f;
		vel = velDir.normalize().times(200f);
		destroyOnHit = true;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			vel.y += Global.spf * 50f;
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			if (other.isSideWallHit())
			{
				fadeSprite = "csnail_projectile_hitwall";
			}
			if (other.isGroundHit())
			{
				fadeSprite = "csnail_projectile_hitground";
			}
			if (other.isCeilingHit())
			{
				yDir = -1;
				fadeSprite = "csnail_projectile_hitground";
			}
			if (!string.IsNullOrEmpty(fadeSprite))
			{
				changePos(other.getHitPointSafe());
				stopMoving();
				destroySelf();
			}
		}
	}
}
