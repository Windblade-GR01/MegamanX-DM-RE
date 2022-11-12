namespace MMXOnline;

public class FakeZeroSwordBeamProj : Projectile
{
	public FakeZeroSwordBeamProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 3f, player, "fakezero_sword_proj", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 315;
		maxTime = 0.75f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
