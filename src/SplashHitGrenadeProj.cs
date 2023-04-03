using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SplashHitGrenadeProj : Projectile
{
	private bool exploded;

	public SplashHitGrenadeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "napalm_sh_grenade", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 176;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		vel = new Point(speed * (float)xDir, -200f);
		useGravity = true;
		reflectableByFlameBurner = true;
		base.collider.wallOnly = true;
		fadeSound = "explosion";
		fadeSprite = "explosion";
		shouldShieldBlock = false;
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && grounded)
		{
			explode();
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer)
		{
			explode();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer)
		{
			explode();
		}
	}

	public void explode()
	{
		if (!exploded)
		{
			exploded = true;
			CollideData hit = Global.level.raycast(pos.addxy(0f, -10f), pos.addxy(0f, 100f), new List<Type> { typeof(Wall) });
			new SplashHitProj(weapon, hit?.getHitPointSafe() ?? pos, xDir, base.owner, base.owner.getNextActorNetId(), sendRpc: true);
			destroySelf();
		}
	}
}
