namespace MMXOnline;

public class FlameMOilSpillProj : Projectile
{
	public FlameMOilSpillProj(Weapon weapon, Point pos, int xDir, float angle, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "flamem_proj_oilspill", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 223;
		maxTime = 8f;
		base.angle = angle;
		pixelPerfectRotation = true;
		destroyOnHit = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isUnderwater())
		{
			destroySelf();
		}
	}
}
