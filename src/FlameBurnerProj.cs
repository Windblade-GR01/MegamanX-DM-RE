namespace MMXOnline;

public class FlameBurnerProj : Projectile
{
	private bool hitWall;

	public FlameBurnerProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "flameburner_proj", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 182;
		maxTime = 0.5f;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = 184;
		}
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		if (!Options.main.lowQualityParticles())
		{
			pixelPerfectRotation = true;
		}
		base.collider.wallOnly = true;
		base.angle = Helpers.randomRange(0, 360);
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
		float progress = time / maxTime;
		if (!Options.main.lowQualityParticles())
		{
			alpha = 1f - progress;
			xScale = 1f + progress * 2f;
			yScale = 1f + progress * 2f;
		}
		_ = ownedByLocalPlayer;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		(damagable as Character)?.unfreezeIfFrozen();
		if (maxTime < 0.475f)
		{
			maxTime = 0.475f;
		}
		stopMoving();
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer && !hitWall)
		{
			hitWall = true;
			vel.multiply(0.5f);
			if (projId == 184)
			{
				new MK2NapalmFlame(weapon, other?.hitData?.hitPoint ?? pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true).useGravity = false;
			}
		}
	}
}
