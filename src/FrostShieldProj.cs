namespace MMXOnline;

public class FrostShieldProj : Projectile
{
	private int state;

	private float stateTime;

	public Anim exhaust;

	public bool noSpawn;

	public FrostShieldProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 3f, 2f, player, "frostshield_start", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 3f;
		projId = 68;
		destroyOnHit = true;
		exhaust = new Anim(pos, "frostshield_exhaust", xDir, null, destroyOnEnd: false);
		isShield = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, new byte[] { 0 });
		}
	}

	public override void update()
	{
		base.update();
		if (!base.owner.isDead)
		{
			if (base.owner.input.isHeld("up", base.owner))
			{
				vel.y = Helpers.clampMin(vel.y - Global.spf * 4f, -5f);
			}
			if (base.owner.input.isHeld("down", base.owner))
			{
				vel.y = Helpers.clampMax(vel.y + Global.spf * 4f, 5f);
			}
		}
		exhaust.pos = pos;
		exhaust.xDir = xDir;
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (state == 0)
		{
			stateTime += Global.spf;
			if (stateTime >= 0.5f)
			{
				state = 1;
				changeSprite("frostshield_proj", resetFrame: true);
			}
		}
		else if (state == 1)
		{
			vel.x += Global.spf * 200f * (float)xDir;
			if (MathF.Abs(vel.x) > 150f)
			{
				vel.x = 150 * xDir;
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			destroySelf();
		}
	}

	public void shatter()
	{
		breakFreeze(base.owner);
		if (ownedByLocalPlayer && !noSpawn)
		{
			new FrostShieldProjAir(weapon, pos, -xDir, vel.x, base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		exhaust?.destroySelf();
		shatter();
	}
}
