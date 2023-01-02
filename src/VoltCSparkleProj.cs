namespace MMXOnline;

public class VoltCSparkleProj : Projectile
{
	public VoltCSparkleProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "voltc_proj_sparkle", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 357;
		vel = new Point(Helpers.randomRange(-200, 200), Helpers.randomRange(-400, -200));
		useGravity = true;
		maxTime = 0.75f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
