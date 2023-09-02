namespace MMXOnline;

public class TriadThunderProjCharged : Projectile
{
	public TriadThunderProjCharged(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "triadthunder_charged", 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 58;
		switch (type)
		{
		case 1:
			maxTime = 1f;
			projId = 248;
			changeSprite("sparkm_proj_spark", resetFrame: true);
			netcodeOverride = NetcodeModel.FavorDefender;
			break;
		case 2:
			projId = 351;
			changeSprite("voltc_proj_ground_thunder", resetFrame: true);
			maxTime = 0.75f;
			wallCrawlSpeed = 150f;
			break;
		default:
			maxTime = 1f;
			break;
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		setupWallCrawl(new Point(xDir, 0f));
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			updateWallCrawl();
		}
	}
}
