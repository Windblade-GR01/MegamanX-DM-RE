namespace MMXOnline;

public class BBuffaloCrashProj : Projectile
{
	public BBuffaloCrashProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, "bbuffalo_proj_crash", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		setIndestructableProperties();
		maxTime = 0.15f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
