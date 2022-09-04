namespace MMXOnline;

public class StingCSpikeProj : Projectile
{
	public StingCSpikeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "stingc_proj_spike", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 240;
		maxTime = 0.75f;
		useGravity = true;
		vel.y = 50f;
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
