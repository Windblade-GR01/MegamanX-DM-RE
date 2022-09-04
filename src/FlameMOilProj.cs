namespace MMXOnline;

public class FlameMOilProj : Projectile
{
	public FlameMOilProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 175f, 0f, player, "flamem_proj_oilball", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 249;
		maxTime = 0.75f;
		useGravity = true;
		vel.y = -150f;
		base.collider.wallOnly = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer && !destroyed)
		{
			new FlameMOilSpillProj(new FlameMOilWeapon(), other.getHitPointSafe(), 1, other.getNormalSafe().angle + 90f, base.owner, base.owner.getNextActorNetId(), rpc: true);
			playSound("flamemOil", forcePlay: false, sendRpc: true);
			destroySelf();
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isUnderwater())
		{
			destroySelf();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is FlameMBigFireProj bigFire && bigFire.ownedByLocalPlayer && !destroyed)
		{
			playSound("flamemOilBurn", forcePlay: false, sendRpc: true);
			bigFire.reignite();
			destroySelf();
		}
	}
}
