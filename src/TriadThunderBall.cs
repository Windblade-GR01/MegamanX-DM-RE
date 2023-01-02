namespace MMXOnline;

public class TriadThunderBall : Projectile
{
	public float startDropTime;

	public TriadThunderBall(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "triadthunder_ball", 4, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 351;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (startDropTime > 0f)
		{
			startDropTime += Global.spf;
			if (startDropTime > 0.075f)
			{
				useGravity = true;
				maxTime = 1f;
			}
		}
	}
}
