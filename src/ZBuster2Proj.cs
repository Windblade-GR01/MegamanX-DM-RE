using System;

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
		hyorogaCode(this, player);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public static void hyorogaCode(Projectile proj, Player player)
	{
		Character character = player.character;
		if (character != null && character.sprite?.name?.Contains("hyoroga") == true)
		{
			proj.xDir = 1;
			proj.angle = 90f;
			proj.pixelPerfectRotation = true;
			proj.incPos(new Point(0f, 10f));
			proj.vel.y = Math.Abs(proj.vel.x);
			proj.vel.x = 0f;
		}
	}
}
