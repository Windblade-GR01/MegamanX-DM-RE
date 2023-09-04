namespace MMXOnline;

public class WheelGSpinWheelProj : Projectile
{
	private float lastHitTime;

	private const float hitCooldown = 0.2f;

	private int bounces;

	public WheelGSpinWheelProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 1f, player, "wheelg_proj_wheel", 13, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 296;
		maxTime = 2f;
		destroyOnHit = false;
		vel = new Point(xDir * 200, -200f);
		useGravity = true;
		base.collider.wallOnly = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		vel.x = xDir * 250;
		if (lastHitTime > 0f)
		{
			vel.x = xDir * 4;
		}
		Helpers.decrementTime(ref lastHitTime);
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		bounces++;
		if ((other.hitData.normal ?? new Point(0f, -1f)).isSideways())
		{
			vel.x *= -1f;
			xDir *= -1;
			incPos(new Point(5 * MathF.Sign(vel.x), 0f));
		}
		else if (bounces < 2)
		{
			vel.y *= -0.5f;
			if (vel.y < -300f)
			{
				vel.y = -300f;
			}
			incPos(new Point(0f, 5 * MathF.Sign(vel.y)));
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (damagable is CrackedWall)
		{
			damager.hitCooldown = 0.2f;
			return;
		}
		lastHitTime = 0.2f;
		if (damagable is Character chr && chr.ownedByLocalPlayer && !chr.isImmuneToKnockback())
		{
			chr.vel = Point.lerp(chr.vel, Point.zero, Global.spf * 10f);
			chr.slowdownTime = 0.25f;
		}
		base.onHitDamagable(damagable);
	}
}
