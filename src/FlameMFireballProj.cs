namespace MMXOnline;

public class FlameMFireballProj : Projectile
{
	public FlameMFireballProj(Weapon weapon, Point pos, int xDir, bool isShort, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "flamem_proj_fireball", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 266;
		fadeSprite = "flamem_anim_fireball_fade";
		maxTime = 0.75f;
		useGravity = true;
		gravityModifier = 0.8f;
		base.collider.wallOnly = true;
		if (isShort)
		{
			vel.x *= 0.5f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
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

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is FlameMOilSpillProj oilSpill && oilSpill.ownedByLocalPlayer)
		{
			playSound("flamemOilBurn", forcePlay: false, sendRpc: true);
			new FlameMBigFireProj(new FlameMOilFireWeapon(), oilSpill.pos, oilSpill.xDir, oilSpill.angle.GetValueOrDefault(), base.owner, base.owner.getNextActorNetId(), rpc: true);
			oilSpill.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
			destroySelf();
		}
	}
}
