namespace MMXOnline;

public class WheelGSpitProj : Projectile
{
	public WheelGSpitProj(Weapon weapon, Point pos, int xDir, Point unitVel, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "wheelg_proj_spit", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 297;
		maxDistance = 150f;
		vel = unitVel.times(400f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
