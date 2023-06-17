using System;
using System.Collections.Generic;

namespace MMXOnline;

public class BusterForcePlasmaProj : Projectile
{
	public HashSet<IDamagable> hitDamagables = new HashSet<IDamagable>();

	public BusterForcePlasmaProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 4f, player, "buster_plasma", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster4_x3_muzzle";
		fadeOnAutoDestroy = true;
		maxTime = 0.5f;
		projId = (int)NewProjIds.BusterForcePlasmaProj;
		destroyOnHit = true;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
        netcodeOverride = NetcodeModel.FavorDefender;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer && hitDamagables.Count < 1 && !hitDamagables.Contains(damagable))
		{
			hitDamagables.Add(damagable);
			float xThreshold = 10f;
			Point targetPos = damagable.actor().getCenterPos();
			float num = MathF.Abs(pos.x - targetPos.x);
			Point spawnPoint = pos;
			if (num > xThreshold)
			{
				spawnPoint = new Point(targetPos.x + xThreshold * (float)Math.Sign(pos.x - targetPos.x), pos.y);
			}
			new BusterForcePlasmaHit(weapon, spawnPoint, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}
}