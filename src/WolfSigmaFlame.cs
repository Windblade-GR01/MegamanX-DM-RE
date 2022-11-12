namespace MMXOnline;

public class WolfSigmaFlame : Projectile
{
	private Point dir;

	public WolfSigmaFlame(Weapon weapon, Point pos, Point dir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "ws_proj_flame", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 218;
		destroyOnHit = false;
		maxTime = 0.35f;
		vel = dir.times(400f);
		this.dir = dir;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (isUnderwater())
		{
			destroySelf();
		}
	}
}
