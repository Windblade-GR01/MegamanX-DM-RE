namespace MMXOnline;

public class SigmaBallProj : Projectile
{
	public SigmaBallProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 2f, player, "sigma_proj_ball", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 216;
		maxTime = 0.5f;
		destroyOnHit = true;
		if (vel.HasValue)
		{
			base.vel = vel.Value.times(speed);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
