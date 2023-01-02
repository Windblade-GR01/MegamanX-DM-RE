namespace MMXOnline;

public class ZBuster3Proj : Projectile
{
	public ZBuster3Proj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 4f, player, "zbuster3", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster3_fade";
		reflectable = true;
		maxTime = 0.5f;
		if (type == 0)
		{
			projId = 121;
		}
		else
		{
			projId = 124;
			damager.flinch = 13;
			damager.damage = 3f;
		}
		ZBuster2Proj.hyorogaCode(this, player);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
