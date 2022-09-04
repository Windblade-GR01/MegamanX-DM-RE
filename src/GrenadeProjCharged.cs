using System;

namespace MMXOnline;

public class GrenadeProjCharged : Projectile
{
	private IDamagable target;

	public GrenadeProjCharged(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, IDamagable target, ushort netProjId)
		: base(weapon, pos, xDir, 400f, 0f, player, "axl_rocket", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		this.target = target;
		vel.x = speed * bulletDir.x;
		vel.y = speed * bulletDir.y;
		pixelPerfectRotation = true;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		base.xDir = xDir;
		base.angle = MathF.Atan2(vel.y, vel.x) * 180f / (float)Math.PI;
		projId = 185;
		maxTime = 0.35f;
		shouldShieldBlock = false;
	}

	public override void update()
	{
		if (ownedByLocalPlayer)
		{
			base.update();
			if (grounded)
			{
				destroySelf();
			}
		}
	}

	public override void onCollision(CollideData other)
	{
		if (ownedByLocalPlayer)
		{
			base.onCollision(other);
			if (other.gameObject is IDamagable damagable && damagable.canBeDamaged(base.owner.alliance, base.owner.id, projId))
			{
				destroySelf();
			}
			else if (other.gameObject is Wall)
			{
				destroySelf();
			}
		}
	}

	public override void onDestroy()
	{
		if (ownedByLocalPlayer && !(time >= maxTime))
		{
			ushort netId = base.owner.getNextActorNetId();
			new GrenadeExplosionProjCharged(weapon, pos, xDir, base.owner, base.angle.Value, target, Math.Sign(vel.x), netId);
		}
	}
}
