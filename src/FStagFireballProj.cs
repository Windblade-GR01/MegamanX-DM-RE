namespace MMXOnline;

public class FStagFireballProj : Projectile
{
	private Wall hitWall;

	public bool launched;

	public FStagFireballProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "fstag_fireball_proj", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 311;
		maxTime = 0.75f;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isUnderwater())
		{
			destroySelf();
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (!ownedByLocalPlayer || !launched)
		{
			return;
		}
		if (hitWall != null && hitWall != other.gameObject)
		{
			destroySelf();
		}
		else if (hitWall == null)
		{
			if (other.isGroundHit())
			{
				hitWall = other.gameObject as Wall;
				changePos(other.getHitPointSafe());
				changeSprite("fstag_fireball_ground", resetFrame: true);
				vel = other.getNormalSafe().leftOrRightNormal(xDir).normalize()
					.times(350f);
			}
			else if (other.isSideWallHit())
			{
				hitWall = other.gameObject as Wall;
				changePos(other.getHitPointSafe());
				changeSprite("fstag_fireball_wall", resetFrame: true);
				vel = other.getNormalSafe().leftOrRightNormal(xDir).normalize()
					.times(350f);
			}
		}
	}
}
