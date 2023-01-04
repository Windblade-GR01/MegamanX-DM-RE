namespace MMXOnline;

public class VoltCBarrierProj : Projectile
{
	public VoltCBarrierProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "voltc_proj_wall", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 356;
		setIndestructableProperties();
		isShield = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
