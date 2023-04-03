namespace MMXOnline;

public class RCProj : Projectile
{
	public RCProj(Weapon weapon, Point pos, int xDir, float additionalXSpeed, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 350f + additionalXSpeed, 1f, player, "ridechaser_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = true;
		reflectableByFlameBurner = true;
		maxTime = 0.5f;
		projId = 396;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
