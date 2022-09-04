namespace MMXOnline;

public class FlameMBigFireProj : Projectile
{
	public FlameMBigFireProj(Weapon weapon, Point pos, int xDir, float angle, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "flamem_proj_bigfire", 26, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 251;
		maxTime = 8f;
		base.angle = angle;
		pixelPerfectRotation = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		if (ownedByLocalPlayer)
		{
			base.update();
			if (isUnderwater())
			{
				destroySelf();
			}
		}
	}

	public void reignite()
	{
		base.frameIndex = 0;
		base.frameTime = 0f;
		time = 0f;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is FlameMOilSpillProj oilSpill && oilSpill.ownedByLocalPlayer && base.frameIndex >= 4)
		{
			playSound("flamemOilBurn", forcePlay: false, sendRpc: true);
			new FlameMBigFireProj(new FlameMOilFireWeapon(), oilSpill.pos, oilSpill.xDir, oilSpill.angle.GetValueOrDefault(), base.owner, base.owner.getNextActorNetId(), rpc: true);
			oilSpill.destroySelf();
		}
	}
}
