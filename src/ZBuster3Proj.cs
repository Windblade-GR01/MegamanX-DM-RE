namespace MMXOnline;

public class ZBuster3Proj : Projectile
{
	public ZBuster3Proj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 4f, player, "zbuster3", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster3_fade";
		reflectable = true;
		maxTime = 0.5f;
		projId = 112;
		ZBuster2Proj.hyorogaCode(this, player);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
