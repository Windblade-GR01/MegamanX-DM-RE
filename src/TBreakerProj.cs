namespace MMXOnline;

public class TBreakerProj : Projectile
{
	public TBreakerProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "tbreaker_shockwave", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 121;
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		shakeCamera(sendRpc: true);
		playSound("crash", forcePlay: false, sendRpc: true);
	}

	public override void update()
	{
		base.update();
		if (isAnimOver())
		{
			destroySelf();
		}
	}
}
