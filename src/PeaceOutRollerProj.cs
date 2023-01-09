namespace MMXOnline;

public class PeaceOutRollerProj : Projectile
{
	private int type;

	private bool split;

	public PeaceOutRollerProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 75f, 3f, player, "ball_por_proj", 1, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 173;
		maxTime = 0.5f;
		if (type == 1)
		{
			maxTime = 0.4f;
		}
		destroyOnHit = false;
		this.type = type;
		xScale = 0.75f * (float)xDir;
		yScale = 0.75f;
		if (vel.HasValue)
		{
			base.vel = vel.Value;
		}
		if (type == 0)
		{
			base.vel.y = 50f;
			useGravity = true;
			gravityModifier = 0.5f;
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
			normal2.multiply(250f);
			destroySelf(fadeSprite);
			split = true;
			playSound("ballPOR", forcePlay: false, sendRpc: true);
			new PeaceOutRollerProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), normal2, rpc: true);
			new PeaceOutRollerProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), normal2.times(-1f), rpc: true);
			destroySelf();
		}
	}
}
