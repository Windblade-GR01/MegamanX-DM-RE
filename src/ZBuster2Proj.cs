namespace MMXOnline;

public class ZBuster2Proj : Projectile
{
	public ZBuster2Proj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 2f, player, "zbuster2", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster2_fade";
		reflectable = true;
		maxTime = 0.5f;
		projId = 110;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
