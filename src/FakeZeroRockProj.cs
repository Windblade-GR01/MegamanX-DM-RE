namespace MMXOnline;

public class FakeZeroRockProj : Projectile
{
	public FakeZeroRockProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "fakezero_rock", 13, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 335;
		maxTime = 1.25f;
		useGravity = true;
		vel = new Point(0f, -500f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
