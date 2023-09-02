using System;

namespace MMXOnline;

public class ZBuster2Proj : Projectile
{
	public ZBuster2Proj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 2f, player, "zbuster2", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster2_fade";
		reflectable = true;
		maxTime = 0.5f;
		fadeOnAutoDestroy = true;
		if (type == 0)
		{
			projId = (int)ProjIds.ZBuster2;
			changeSprite("buster2", resetFrame: true);
			damager.damage = 2;
			damager.flinch = 13;
		}
		else if (type == 2) {
			maxTime = 0.25f;
			projId = (int)NewProjIds.ZBuster2k;
			changeSprite("buster2", resetFrame: true);
			damager.damage = 2;
			damager.flinch = 13;
			fadeOnAutoDestroy = true;
		}
		else if (type == 3) {
			maxTime = 0.5f;
			projId = (int)NewProjIds.AZBuster;
			changeSprite("azbuster", resetFrame: true);
			damager.damage = 2;
			damager.flinch = 13;
			fadeSprite = "buster3_fade";
			fadeOnAutoDestroy = true; 
		}else {
			projId = (int)ProjIds.ZBuster2b;
		}
		
		Character character = player.character;
		if (character != null && character.isBlackZero2()) {
			if (character.isNightshadeZero()) {
				damager.flinch = 4;
			} else {
				damager.flinch = 0;
			}
		}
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
			proj.incPos(new Point(0f, 10f));
			proj.vel.y = Math.Abs(proj.vel.x);
			proj.vel.x = 0f;
		}
	}
}

public class ZBuster1KProj : Projectile {
	public ZBuster1KProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 1f, player, "zbuster2_alt", 6, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "zbuster2_alt_fade";
		reflectable = true;
		maxTime = 0.25f;
		projId = (int)NewProjIds.ZBuster1k;
		fadeOnAutoDestroy = true;
		Character character = player.character;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
public class AZBusterProj : Projectile
{
	public AZBusterProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 2f, player, "azbuster", 13, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster3_fade";
		projId = (int)NewProjIds.AZBuster;
		reflectable = true;
		Character character = player.character;
		nonReflectableByFlameBurner = true;
		maxTime = 0.5f;
		fadeOnAutoDestroy = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}