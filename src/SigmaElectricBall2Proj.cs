namespace MMXOnline;

public class SigmaElectricBall2Proj : Projectile
{
	public SigmaElectricBall2Proj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 5f, player, "sigma2_ball2", 26, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 275;
		destroyOnHit = false;
		maxTime = 0.4f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
