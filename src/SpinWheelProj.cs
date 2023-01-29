namespace MMXOnline;

public class SpinWheelProj : Projectile
{
	private int started;

	private float startedTime;

	public Anim sparks;

	private float soundTime;

	private float startMaxTime = 2.5f;

	private float lastHitTime;

	private const float hitCooldown = 0.33f;

	public SpinWheelProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "spinwheel_start", 0, 0.33f, netProjId, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		projId = 34;
		if (base.collider != null)
		{
			base.collider.isTrigger = false;
			base.collider.wallOnly = true;
		}
		if (started == 0 && sprite.isAnimOver())
		{
			started = 1;
			changeSprite("spinwheel_proj", resetFrame: true);
			useGravity = true;
			base.collider.isTrigger = false;
			base.collider.wallOnly = true;
		}
		if (started == 1)
		{
			startedTime += Global.spf;
			if (startedTime > 1f)
			{
				started = 2;
				maxTime = startMaxTime;
			}
		}
		if (started == 2)
		{
			vel.x = xDir * 250;
			if (lastHitTime > 0f)
			{
				vel.x = xDir * 4;
			}
			Helpers.decrementTime(ref lastHitTime);
			if (Global.level.checkCollisionActor(this, 0f, -1f) == null)
			{
				CollideData collideData = Global.level.checkCollisionActor(this, xDir, 0f, vel);
				if (collideData != null && collideData.hitData != null && !collideData.hitData.normal.Value.isAngled())
				{
					xDir *= -1;
					if (sparks != null)
					{
						sparks.xDir *= -1;
					}
					maxTime = startMaxTime;
					startMaxTime -= 0.2f;
				}
			}
			soundTime += Global.spf;
			if (soundTime > 0.15f)
			{
				soundTime = 0f;
			}
		}
		if (started > 0 && grounded && !destroyed)
		{
			if (sparks == null)
			{
				sparks = new Anim(pos, "spinwheel_sparks", xDir, null, destroyOnEnd: false);
			}
			sparks.pos = pos.addxy(-xDir * 10, 10f);
			sparks.visible = true;
		}
		else if (sparks != null)
		{
			sparks.visible = false;
		}
	}

	public override void onDestroy()
	{
		if (sparks != null)
		{
			sparks.destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (damagable is CrackedWall)
		{
			damager.hitCooldown = 0.33f;
			return;
		}
		lastHitTime = 0.33f;
		if (damagable is Character chr && chr.ownedByLocalPlayer && !chr.isImmuneToKnockback())
		{
			chr.vel = Point.lerp(chr.vel, Point.zero, Global.spf * 10f);
			chr.slowdownTime = 0.25f;
		}
		base.onHitDamagable(damagable);
	}
}
