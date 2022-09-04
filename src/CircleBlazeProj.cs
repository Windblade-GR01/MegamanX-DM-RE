namespace MMXOnline;

public class CircleBlazeProj : Projectile
{
	private bool hitWall;

	private bool exploded;

	public CircleBlazeProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 250f, 0f, player, "circleblaze_proj", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 212;
		fadeSound = "circleBlazeExplosion";
		maxTime = 0.5f;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		pixelPerfectRotation = true;
		base.collider.wallOnly = true;
		base.angle = vel.angle;
		if (isUnderwater())
		{
			destroySelf();
		}
		else if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		_ = ownedByLocalPlayer;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		(damagable as Character)?.unfreezeIfFrozen();
		base.onHitDamagable(damagable);
		explode();
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer && !hitWall)
		{
			hitWall = true;
			explode();
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
	}

	public void explode()
	{
		if (ownedByLocalPlayer && !exploded)
		{
			exploded = true;
			new CircleBlazeExplosionProj(weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), sendRpc: true);
		}
	}
}
