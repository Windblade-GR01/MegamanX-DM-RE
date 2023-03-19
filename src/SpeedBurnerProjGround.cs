namespace MMXOnline;

public class SpeedBurnerProjGround : Projectile
{
	public SpeedBurnerProjGround(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0, 1f, player, "speedburner_ground", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.198f;
		destroyOnHit = true;
		base.frameIndex = Helpers.randomRange(0, 2);
		projId = (int)ProjIds.SpeedBurnerTrail;;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		projId = (int)ProjIds.SpeedBurner;
		
	}

	public override void update()
	{
		base.update();
	}
}
