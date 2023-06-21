using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class BusterStockProj : Projectile {
	public BusterStockProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350, 2f, player, "buster_unpo", 0, 0, netProjId, player.ownedByLocalPlayer) {
		fadeSprite = "buster3_fade";
		fadeOnAutoDestroy = true;
		reflectable = true;
		maxTime = 0.5f;
		projId = (int)NewProjIds.BusterStockProj;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}