namespace MMXOnline;

public class VileBombProj : Projectile
{
	private int type;

	private bool split;

	public VileBombProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 100f, 2f, player, (type == 0) ? "vile_bomb_air" : "vile_bomb_ground", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 169;
		if (type == 0)
		{
			maxTime = 0.55f;
			reflectableByFlameBurner = true;
		}
		if (type == 1)
		{
			maxTime = 0.3f;
			damager.damage = 2;
		}
		destroyOnHit = true;
		this.type = type;
		if (vel.HasValue)
		{
			base.vel = vel.Value;
		}
		if (type == 0)
		{
			fadeSprite = "explosion";
			fadeSound = "explosion";
			useGravity = true;
		}
		else
		{
			projId = 170;
			fadeSprite = "vile_stun_shot_fade";
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer && other.gameObject.collider.isClimbable && !split && type == 0)
		{
			Point? normal = other?.hitData?.normal;
			normal = ((!normal.HasValue) ? new Point?(new Point(1f, 0f)) : new Point?(normal.Value.leftNormal()));
			Point normal2 = normal.Value;
			normal2.multiply(300f);
			destroySelf(fadeSprite);
			split = true;
			new VileBombProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), normal2, rpc: true);
			new VileBombProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), normal2.times(-1f), rpc: true);
			destroySelf();
		}
	}
}
