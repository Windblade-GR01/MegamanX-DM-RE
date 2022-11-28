namespace MMXOnline;

public class ShinMessenkouProj : Projectile
{
	private int state;

	public ShinMessenkouProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 5f, player, "shinmessenkou_start", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.6f;
		destroyOnHit = false;
		projId = 110;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (state == 0 && isAnimOver())
		{
			state = 1;
			changeSprite("shinmessenkou_proj", resetFrame: true);
			vel.y = -300f;
		}
	}
}
