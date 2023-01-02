namespace MMXOnline;

public class DrDopplerBallProj : Projectile
{
	public DrDopplerBallProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 250f, 3f, player, (type == 0) ? "drdoppler_proj_ball" : "drdoppler_proj_ball2", 1, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		if (type == 0)
		{
			projId = 378;
		}
		else
		{
			projId = 379;
			damager.damage = 0f;
			destroyOnHit = false;
		}
		maxTime = 0.75f;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
