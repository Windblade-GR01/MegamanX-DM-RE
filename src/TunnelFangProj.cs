namespace MMXOnline;

public class TunnelFangProj : Projectile
{
	private int state;

	private float stateTime;

	public Anim exhaust;

	private int type;

	private float sparksCooldown;

	public TunnelFangProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 100f, 0.5f, player, "tunnelfang_proj", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1.25f;
		projId = 70;
		exhaust = new Anim(pos, "tunnelfang_exhaust", xDir, null, destroyOnEnd: false);
		exhaust.setzIndex(zIndex - 100);
		destroyOnHit = false;
		this.type = type;
		if (type != 0)
		{
			vel.x = 0f;
			vel.y = ((type == 1) ? (-100) : 100);
			projId = 71;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref sparksCooldown);
		exhaust.pos = pos;
		exhaust.xDir = xDir;
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (state == 0)
		{
			if (type == 0)
			{
				if (stateTime > 0.15f)
				{
					vel.x = 0f;
				}
			}
			else if (type == 1 || type == 2)
			{
				if (stateTime > 0.15f)
				{
					vel.y = 0f;
				}
				if (stateTime > 0.15f && stateTime < 0.3f)
				{
					vel.x = 100 * xDir;
				}
				else
				{
					vel.x = 0f;
				}
			}
			stateTime += Global.spf;
			if (stateTime >= 0.75f)
			{
				state = 1;
			}
		}
		else if (state == 1)
		{
			vel.x += Global.spf * 500f * (float)xDir;
			if (MathF.Abs(vel.x) > 350f)
			{
				vel.x = 350 * xDir;
			}
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer)
		{
			vel.x = 4 * xDir;
		}
		if (!(damagable is CrackedWall))
		{
			time -= Global.spf;
			if (time < 0f)
			{
				time = 0f;
			}
		}
		if (sparksCooldown == 0f)
		{
			playSound("tunnelFangDrill");
			new Anim(pos, "tunnelfang_sparks", xDir, null, destroyOnEnd: true).setzIndex(zIndex + 100);
			sparksCooldown = 0.25f;
		}
		if (damagable is Character chr && chr.ownedByLocalPlayer && !chr.isImmuneToKnockback())
		{
			chr.vel = Point.lerp(chr.vel, Point.zero, Global.spf * 10f);
			chr.slowdownTime = 0.25f;
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		exhaust?.destroySelf();
	}
}
