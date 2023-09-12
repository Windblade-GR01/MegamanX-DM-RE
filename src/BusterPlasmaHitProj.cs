namespace MMXOnline;

public class BusterPlasmaHitProj : Projectile
{
	public BusterPlasmaHitProj(
		Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 10, 1f, player, "buster_plasma_hit", 0, 0.25f, netProjId, player.ownedByLocalPlayer
	) {
		fadeSprite = "buster_plasma_hit_exhaust";
		fadeOnAutoDestroy = true;
		maxTime = 2f;
		projId = 7;
		destroyOnHit = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
