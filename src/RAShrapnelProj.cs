using System;

namespace MMXOnline;

public class RAShrapnelProj : Projectile
{
	public RAShrapnelProj(Weapon weapon, Point pos, string spriteName, int xDir, bool hasRaColorShader, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, spriteName, 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.35f;
		vel = default(Point);
		projId = 184;
		base.globalCollider = new Collider(new Rect(0f, 0f, 10f, 10f).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
		if (hasRaColorShader)
		{
			setRaColorShader();
		}
		if (rpc)
		{
			byte[] spriteIndexBytes = BitConverter.GetBytes((ushort)Global.spriteNames.IndexOf(spriteName));
			byte hasRaColorShaderByte = (byte)(hasRaColorShader ? 1 : 0);
			rpcCreate(pos, player, netProjId, xDir, spriteIndexBytes[0], spriteIndexBytes[1], hasRaColorShaderByte);
		}
	}
}
