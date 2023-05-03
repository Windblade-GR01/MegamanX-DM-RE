namespace MMXOnline;

public class FlameBurnerProj : Projectile
{
	private bool hitWall;

	private bool hitEnemy = false;

	public FlameBurnerProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "flameburner_proj", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 229;
		maxTime = 0.4f;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = 231;
		}
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		base.collider.wallOnly = true;
		base.angle = Helpers.randomRange(0, 360);
		destroyOnHit = false;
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
			if (progress <= 0.5) {
				alpha = 1;
			} else {
				alpha = 1f - MathF.Pow((progress - 0.5f) * 2f, 2);
			}
			xScale = 1f + progress * 1.5f;
			yScale = 1f + progress * 1.5f;
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (!hitEnemy) {
			(damagable as Character)?.unfreezeIfFrozen();
			hitEnemy = true;
			vel.multiply(0.5f);
			if (time < 0.2) {
				time = 0.2f;
			}
		}
		//stopMoving();
		base.onHitDamagable(damagable);
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer && !hitWall)
		{
			hitWall = true;
			vel.multiply(0.5f);
			if (projId == 231)
			{
				new MK2NapalmFlame(weapon, other?.hitData?.hitPoint ?? pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true).useGravity = false;
			}
		}
	}
}
