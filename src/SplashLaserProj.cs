namespace MMXOnline;

public class SplashLaserProj : Projectile
{
	public float maxSpeed = 400;

	public SplashLaserProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 400, 1f, player, "splashlaser_proj", 0, 0.45f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "splashlaser_fade";
		projId = 209;
		maxTime = 0.4f;
		useGravity = true;
		gravityModifier = 1f;
		xScale = 0.5f;
		yScale = 0.5f;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		destroyOnHit = true;
		shouldShieldBlock = false;
		updateAngle();
		if (sendRpc)
		{
			rpcCreateAngle(pos, player, netProjId, getRpcAngle());
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public override void update()
	{
		if(time >= 0.2f){
			damager.damage = 0f;
		}
		base.update();
		updateAngle();
		_ = ownedByLocalPlayer;
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is Character chr)
		{
			chr.burnTime = 0f;
		}
	}
}
