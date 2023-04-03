namespace MMXOnline;

public class CrushCProj : Projectile
{
	private bool once;

	public CrushCProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 200f, 3f, player, "crushc_proj", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 360;
		maxDistance = 150f;
		reflectableByFlameBurner = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (damagable is Character chr)
		{
			chr.vel = Point.lerp(chr.vel, Point.zero, Global.spf * 10f);
			chr.slowdownTime = 0.25f;
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (once)
		{
			return;
		}
		once = true;
		Point? normal = other?.hitData?.normal;
		if (normal.HasValue)
		{
			if (normal.Value.x == 0f)
			{
				normal = new Point(-1f, 0f);
			}
			normal = normal.Value.leftNormal();
			vel = normal.Value.times(speed);
			if (vel.y > 0f)
			{
				vel = vel.times(-1f);
			}
		}
		else
		{
			normal = new Point(0f, 1f);
		}
	}
}
