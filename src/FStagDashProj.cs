namespace MMXOnline;

public class FStagDashProj : Projectile
{
	public FStagDashProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, (type == 0) ? "fstag_fire_dash" : "fstag_fire_updash", 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 309;
		setIndestructableProperties();
		if (isUnderwater())
		{
			visible = false;
		}
		if (type == 2)
		{
			yDir = -1;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
