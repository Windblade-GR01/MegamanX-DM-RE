namespace MMXOnline;

public class WSpongeChainSpinProj : Projectile
{
	public WSpongeChainSpinProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "wsponge_vine_spin_shield", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 272;
		setIndestructableProperties();
		iceShield = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
