using System;
using System.Collections.Generic;

namespace MMXOnline;

public class SpeedBurnerProj : Projectile
{
	private float groundSpawnTime;

	private float airSpawnTime;

	private int groundSpawns;

	public SpeedBurnerProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 275f, 1f, player, "speedburner_start", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.6f;
		fadeSprite = "speedburner_fade";
		fadeOnAutoDestroy = true;
		projId = (int)ProjIds.SpeedBurner;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (sprite.name == "speedburner_start")
		{
			if (!isAnimOver())
			{
				return;
			}
			changeSprite("speedburner_proj", resetFrame: true);
		}
		Helpers.decrementTime(ref groundSpawnTime);
		Helpers.decrementTime(ref airSpawnTime);
		CollideData hit = Global.level.raycast(pos, pos.addxy(0f, 30f), new List<Type> { typeof(Wall) });
		if (hit?.gameObject is Wall && groundSpawnTime == 0f)
		{
			Point spawnPos = pos.addxy(-15 * xDir, 0f);
			spawnPos.y = hit.hitData.hitPoint.Value.y;
			new SpeedBurnerProjGround(weapon, spawnPos, xDir, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			groundSpawns++;
			groundSpawnTime = 0.05f;
		}
		if (airSpawnTime == 0f)
		{
			new Anim(pos.addxy(Helpers.randomRange(-10, 10), Helpers.randomRange(-10, 10)), "speedburner_dust", xDir, null, destroyOnEnd: true)
			{
				vel = 
				{
					x = 50 * xDir,
					y = 10f
				}
			};
			airSpawnTime = 0.05f;
		}
	}
}
