namespace MMXOnline;

public class CircleBlazeExplosionProj : Projectile
{
	public CircleBlazeExplosionProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "circleblaze_fade", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		projId = 232;
		shouldShieldBlock = false;
		if (sendRpc)
		{
			rpcCreate(pos, base.owner, netProjId, xDir);
		}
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
