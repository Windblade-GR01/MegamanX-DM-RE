namespace MMXOnline;

public class TriadThunderQuake : Projectile
{
	public TriadThunderQuake(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "triadthunder_charged_quake", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		useGravity = false;
		projId = 59;
		maxTime = 0.25f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
