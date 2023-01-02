namespace MMXOnline;

public class VoltCChargeProj : Projectile
{
	public VoltCChargeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "voltc_proj_charge", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 355;
		setIndestructableProperties();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
