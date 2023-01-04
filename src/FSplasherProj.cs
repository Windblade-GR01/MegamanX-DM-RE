namespace MMXOnline;

public class FSplasherProj : Projectile
{
	public FSplasherProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "fsplasher_proj", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 128;
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
