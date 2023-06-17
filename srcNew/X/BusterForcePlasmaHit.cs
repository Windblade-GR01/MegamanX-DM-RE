namespace MMXOnline;

public class BusterForcePlasmaHit : Projectile
{
	public BusterForcePlasmaHit(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "buster_plasma_hit", 0, 0.33f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster_plasma_hit_exhaust";
		fadeOnAutoDestroy = true;
		maxTime = 1f;
		projId = (int)NewProjIds.BusterForcePlasmaHit;
		destroyOnHit = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}