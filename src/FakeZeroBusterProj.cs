namespace MMXOnline;

public class FakeZeroBusterProj : Projectile
{
	public FakeZeroBusterProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 2f, player, "fakezero_buster_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 332;
		reflectable = true;
		maxTime = 0.75f;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
