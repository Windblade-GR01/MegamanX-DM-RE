namespace MMXOnline;

public class FakeZeroRockProj : Projectile
{
	public FakeZeroRockProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "fakezero_rock", 13, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 334;
		maxTime = 1.25f;
		useGravity = true;
		vel = new Point(0f, -500f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
