namespace MMXOnline;

public class X3SaberProj : Projectile
{
	public X3SaberProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 4f, player, "zsaber_shot", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = false;
		destroyOnHit = false;
		projId = (int)NewProjIds.X3SaberProj;
		maxTime = 0.5f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
