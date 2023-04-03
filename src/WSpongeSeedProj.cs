using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class WSpongeSeedProj : Projectile
{
	private bool once;

	public WSpongeSeedProj(Weapon weapon, Point pos, int xDir, Point vel, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "wsponge_seed", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 289;
		maxTime = 2f;
		destroyOnHit = true;
		useGravity = true;
		reflectableByFlameBurner = true;
		startSound = "wspongeSeed";
		base.collider.wallOnly = true;
		base.vel = vel;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			plantSeed(other);
		}
	}

	public void plantSeed(CollideData other)
	{
		if (ownedByLocalPlayer && !once)
		{
			once = true;
			int type = 0;
			if (other == null)
			{
				type = 0;
			}
			else if (other.isSideWallHit())
			{
				type = 1;
			}
			else if (other.isCeilingHit())
			{
				type = 2;
			}
			List<CollideData> triggerList = Global.level.getTriggerList(this, 0f, 0f, null);
			WSpongeSpike seedSpike = new WSpongeSpike(weapon, other?.getHitPointSafe() ?? getCenterPos(), -xDir, type, base.owner, base.owner.getNextActorNetId(), rpc: true);
			if (triggerList.Any((CollideData t) => t.gameObject is WSpongeSpike))
			{
				seedSpike.incPos(new Point(Helpers.randomRange(-2, 2), 0f));
			}
			base.owner.seeds.Add(seedSpike);
			if (base.owner.seeds.Count > 8)
			{
				base.owner.seeds[0].destroySelf();
			}
			destroySelf();
		}
	}
}
