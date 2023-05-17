namespace MMXOnline;

public class ZBuster3Proj : Projectile
{
	public ZBuster3Proj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 3f, player, "zbuster3", 13, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster3_fade";
		reflectable = true;
		maxTime = 0.5f;
		fadeOnAutoDestroy = true;
		if (type == 0) {
			projId = (int)ProjIds.ZBuster3;
		}
		else if (type == 2) {
			maxTime = 0.25f;
			projId = (int)NewProjIds.ZBuster3k;
			damager.flinch = 26;
			damager.damage = 3f;
			fadeOnAutoDestroy = true;
			nonReflectableByFlameBurner = true;
			forceDeflect = true;
		} else {
			projId = (int)ProjIds.ZBuster3b;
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
