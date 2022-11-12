namespace MMXOnline;

public class MK2NapalmFlame : Projectile
{
	public MK2NapalmFlame(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "napalm2_flame", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 164;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		useGravity = true;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
		gravityModifier = 0.25f;
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			if (isUnderwater())
			{
				destroySelf();
			}
			else if (base.loopCount > 8)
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
