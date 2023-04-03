namespace MMXOnline;

public class AcidBurstProjSmall : Projectile
{
	public AcidBurstProjSmall(Weapon weapon, Point pos, int xDir, Point vel, ProjIds projId, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 0f, player, "acidburst_proj_small", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		useGravity = true;
		reflectableByFlameBurner = true;
		maxTime = 1.5f;
		base.projId = (int)projId;
		fadeSprite = "acidburst_fade";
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
			checkUnderwater();
		}
	}

	public void checkUnderwater()
	{
		if (isUnderwater())
		{
			destroySelfNoEffect();
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer)
		{
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (ownedByLocalPlayer)
		{
			acidFadeEffect();
		}
		base.onHitDamagable(damagable);
	}
}
