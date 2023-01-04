namespace MMXOnline;

public class QuakeBlazerFlamePart : Projectile
{
	public QuakeBlazerFlamePart(Weapon weapon, Point pos, int xDir, Point vel, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "quakeblazer_part", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 113;
		useGravity = true;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
		base.vel = vel;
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
			if (grounded)
			{
				vel = default(Point);
			}
			if (isUnderwater())
			{
				destroySelf();
			}
			else if (isAnimOver())
			{
				destroySelf();
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		_ = ownedByLocalPlayer;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
	}
}
