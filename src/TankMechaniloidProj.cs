namespace MMXOnline;

public class TankMechaniloidProj : Projectile
{
	public TankMechaniloidProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "sigma2_tank_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 285;
		destroyOnHit = true;
		maxTime = 0.5f;
		destroyOnHitWall = true;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
