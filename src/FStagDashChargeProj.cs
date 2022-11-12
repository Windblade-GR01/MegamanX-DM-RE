namespace MMXOnline;

public class FStagDashChargeProj : Projectile
{
	public FStagDashChargeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "fstag_fire_body", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 289;
		setIndestructableProperties();
		if (isUnderwater())
		{
			visible = false;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
