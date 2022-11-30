namespace MMXOnline;

public class WolfSigmaBall : Projectile
{
	private Point dir;

	private bool once;

	public WolfSigmaBall(Weapon weapon, Point pos, Point dir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 5f, player, "ws_proj_ball", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 219;
		destroyOnHit = false;
		maxTime = 0.5f;
		this.dir = dir;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		if (base.frameIndex > 3 && !once)
		{
			once = true;
			playSound("energyBall");
			vel = dir.times(400f);
		}
		base.update();
	}
}
