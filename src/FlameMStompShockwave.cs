namespace MMXOnline;

public class FlameMStompShockwave : Projectile
{
	public FlameMStompShockwave(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "flamem_proj_shockwave", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.75f;
		projId = 221;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isAnimOver())
		{
			destroySelf();
		}
	}
}
