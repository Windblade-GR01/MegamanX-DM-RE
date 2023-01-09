namespace MMXOnline;

public class BHornetCursorProj : Projectile
{
	public BlastHornet bh;

	public Actor target;

	public BHornetCursorProj(Weapon weapon, Point pos, int xDir, Point unitDir, BlastHornet bh, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "bhornet_particle_aim_small", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		base.weapon = weapon;
		this.bh = bh;
		if (ownedByLocalPlayer)
		{
			maxTime = 0.6f;
		}
		projId = 378;
		destroyOnHit = false;
		vel = unitDir.times(200f);
		setIndestructableProperties();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (ownedByLocalPlayer && target != null)
		{
			changePos(getTargetPos());
			if (target.pos.distanceTo(bh.pos) > 200f || target.destroyed)
			{
				target = null;
				destroySelf();
			}
		}
	}

	public Point getTargetPos()
	{
		if (target is Character chr)
		{
			return chr.getParasitePos();
		}
		return target.getCenterPos();
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer && target == null)
		{
			Actor hitActor = damagable.actor();
			target = hitActor;
			stopMoving();
			time = 0f;
			maxTime = 6f;
			playSound("bhornetLockOn", forcePlay: false, sendRpc: true);
			changeSprite("bhornet_particle_aim_big", resetFrame: true);
		}
	}

	public override void render(float x, float y)
	{
		if (target != null && !ownedByLocalPlayer)
		{
			Point diff = getTargetPos().subtract(pos);
			base.render(x + diff.x, y + diff.y);
		}
		else
		{
			base.render(x, y);
		}
	}
}
