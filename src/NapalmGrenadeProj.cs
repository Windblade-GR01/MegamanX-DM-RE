namespace MMXOnline;

public class NapalmGrenadeProj : Projectile
{
	private bool exploded;

	public NapalmGrenadeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "napalm_grenade", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 174;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		vel = new Point(speed * (float)xDir, -200f);
		useGravity = true;
		base.collider.wallOnly = true;
		reflectableByFlameBurner = true;
		fadeSound = "explosion";
		fadeSprite = "explosion";
		shouldShieldBlock = false;
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && grounded)
		{
			explode();
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer)
		{
			xDir *= -1;
			explode();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer)
		{
			explode();
		}
	}

	public void explode()
	{
		if (!exploded)
		{
			exploded = true;
			for (int i = -3; i <= 3; i++)
			{
				new NapalmPartProj(weapon, pos.addxy(0f, 0f), 1, base.owner, base.owner.getNextActorNetId(), isTimeOffset: false, i * 10, rpc: true);
				new NapalmPartProj(weapon, pos.addxy(0f, 0f), 1, base.owner, base.owner.getNextActorNetId(), isTimeOffset: true, i * 10, rpc: true);
			}
			destroySelf();
		}
	}
}
