namespace MMXOnline;

public class SpeedBurnerProjGround : Projectile
{
	public SpeedBurnerProjGround(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 275f, 1f, player, "speedburner_ground", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.4f;
		destroyOnHit = true;
		base.frameIndex = Helpers.randomRange(0, 2);
		projId = 45;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
