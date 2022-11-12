using System;

namespace MMXOnline;

public class RAShrapnelProj : Projectile
{
	public RAShrapnelProj(Weapon weapon, Point pos, string spriteName, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, spriteName, 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.35f;
		vel = default(Point);
		projId = 167;
		globalCollider = new Collider(new Rect(0f, 0f, 10f, 10f).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, 0, new Point(0f, 0f));
		if (rpc)
		{
			byte[] spriteIndexBytes = BitConverter.GetBytes((ushort)Global.spriteNames.IndexOf(spriteName));
			rpcCreate(pos, player, netProjId, xDir, spriteIndexBytes[0], spriteIndexBytes[1]);
		}
	}
}
