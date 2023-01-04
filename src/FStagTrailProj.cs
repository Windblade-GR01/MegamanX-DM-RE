namespace MMXOnline;

public class FStagTrailProj : Projectile
{
	private float sparkTime;

	public FStagTrailProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "fstag_fire_trail", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 309;
		setIndestructableProperties();
		if (isUnderwater())
		{
			destroySelf();
		}
		else if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref sparkTime);
		if (sparkTime <= 0f)
		{
			sparkTime = 0.1f;
			new Anim(getFirstPOIOrDefault(), "fstag_fire_trail_extra", xDir, null, destroyOnEnd: true);
		}
		if (ownedByLocalPlayer && isAnimOver())
		{
			destroySelf();
		}
	}
}
