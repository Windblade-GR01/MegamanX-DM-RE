namespace MMXOnline;

public class WSpongeChainSpinProj : Projectile
{
	public WSpongeChainSpinProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 1f, player, "wsponge_vine_spin_shield", 26, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 291;
		setIndestructableProperties();
		isDeflectShield = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
