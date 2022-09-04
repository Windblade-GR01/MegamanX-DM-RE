namespace MMXOnline;

public class MechBusterProj : Projectile
{
	public MechBusterProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 4f, player, "goliath_proj", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 149;
		maxTime = 0.75f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
