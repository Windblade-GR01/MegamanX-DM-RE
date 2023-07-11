namespace MMXOnline;

public class BusterForcePlasmaHit : Projectile
{
	public BusterForcePlasmaHit(
		Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 10, 0, player, "buster_plasma_hit", 4, 0.75f, netProjId, player.ownedByLocalPlayer
	) {
		fadeSprite = "buster_plasma_hit_exhaust";
		fadeOnAutoDestroy = true;
		maxTime = 2f;
		projId = (int)NewProjIds.BusterForcePlasmaHit;
		destroyOnHit = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
        netcodeOverride = NetcodeModel.FavorDefender;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
	}
}