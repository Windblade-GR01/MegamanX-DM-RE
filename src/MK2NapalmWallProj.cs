namespace MMXOnline;

public class MK2NapalmWallProj : Projectile
{
	public MK2NapalmWallProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "napalm2_wall", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1f;
		projId = 162;
		vel = new Point(0f, -200f);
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
		if (ownedByLocalPlayer && isUnderwater())
		{
			destroySelf();
		}
	}
}
