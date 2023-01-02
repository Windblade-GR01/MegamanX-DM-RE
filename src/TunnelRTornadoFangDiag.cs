namespace MMXOnline;

public class TunnelRTornadoFangDiag : Projectile
{
	public TunnelRTornadoFangDiag(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "tunnelr_proj_drill", 13, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1.5f;
		projId = 345;
		destroyOnHit = false;
		vel = new Point(xDir * 150, -150f);
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
