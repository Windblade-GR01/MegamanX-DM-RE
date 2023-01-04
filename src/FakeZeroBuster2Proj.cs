namespace MMXOnline;

public class FakeZeroBuster2Proj : Projectile
{
	public FakeZeroBuster2Proj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 3f, player, "fakezero_buster2_proj", 26, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 332;
		maxTime = 0.75f;
		reflectable = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
