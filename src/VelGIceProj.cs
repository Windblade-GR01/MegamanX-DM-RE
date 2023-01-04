namespace MMXOnline;

public class VelGIceProj : Projectile
{
	public VelGIceProj(Weapon weapon, Point pos, int xDir, Point vel, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "velg_proj_ice", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 272;
		maxTime = 0.75f;
		useGravity = true;
		base.vel = vel;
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
