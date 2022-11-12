namespace MMXOnline;

public class TankMechaniloidProj : Projectile
{
	public TankMechaniloidProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "sigma2_tank_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 266;
		destroyOnHit = true;
		maxTime = 0.5f;
		netcodeOverride = NetcodeModel.FavorDefender;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			destroySelf();
		}
	}
}
