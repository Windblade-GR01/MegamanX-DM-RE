using System;
using System.Collections.Generic;

namespace MMXOnline;

public class BusterForcePlasmaProj : Projectile {
	public HashSet<IDamagable> hitDamagables = new HashSet<IDamagable>();

	public BusterForcePlasmaProj(
		Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 360, 4f, player, "buster_plasma", 26, 0.25f, netProjId, player.ownedByLocalPlayer
	) {
		fadeSprite = "buster4_x3_muzzle";
		fadeOnAutoDestroy = true;
		maxTime = 0.5f;
		projId = (int)NewProjIds.BusterForcePlasmaProj;
		destroyOnHit = true;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
		xScale = 0.75f;
		yScale = 0.75f;
		releasePlasma = true;
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
	}
}
