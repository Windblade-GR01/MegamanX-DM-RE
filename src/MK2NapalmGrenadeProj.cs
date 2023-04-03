namespace MMXOnline;

public class MK2NapalmGrenadeProj : Projectile
{
	public MK2NapalmGrenadeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "napalm_grenade2", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 175;
		base.vel = new Point(speed * (float)xDir, -200f);
		useGravity = true;
		base.collider.wallOnly = true;
		reflectableByFlameBurner = true;
		fadeSound = "explosion";
		fadeSprite = "explosion";
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && grounded)
		{
			destroySelf();
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			Point destroyPos = other?.hitData?.hitPoint ?? pos;
			changePos(destroyPos);
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		if (ownedByLocalPlayer)
		{
			new MK2NapalmProj(weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}
}
