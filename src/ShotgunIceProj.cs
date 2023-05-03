namespace MMXOnline;

public class ShotgunIceProj : Projectile
{
	public int type;

	public float sparkleTime;

	public Character hitChar;

	public float maxSpeed = 400f;

	public ShotgunIceProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, Character hitChar = null, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 1f, player, "shotgun_ice", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 24;
		maxTime = 0.4f;
		this.hitChar = hitChar;
		if (type == 1)
		{
			changeSprite("shotgun_ice_piece", resetFrame: true);
		}
		fadeSprite = "buster1_fade";
		this.type = type;
		if (vel.HasValue)
		{
			base.vel = vel.Value;
		}
		reflectable = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05)
		{
			sparkleTime = 0f;
			new Anim(pos, "shotgun_ice_sparkles", 1, null, destroyOnEnd: true);
		}
	}

	public void onHit()
	{
		if (ownedByLocalPlayer && type == 0)
		{
			destroySelf();
			Character chr = null;
			//new ShotgunIceProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), new Point(0f - vel.x, 0f - maxSpeed), chr, rpc: true);
			new ShotgunIceProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), new Point(0f - vel.x, (0f - maxSpeed) * 0.5f), chr, rpc: true);
			new ShotgunIceProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), new Point(0f - vel.x, 0f), chr, rpc: true);
			new ShotgunIceProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), new Point(0f - vel.x, maxSpeed * 0.5f), chr, rpc: true);
			//new ShotgunIceProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), new Point(0f - vel.x, maxSpeed), chr, rpc: true);
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer && other.gameObject.collider.isClimbable)
		{
			onHit();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (ownedByLocalPlayer)
		{
			playSound("shotgunicehitX1", forcePlay: false, sendRpc: true);
			onHit();
		}
		base.onHitDamagable(damagable);
	}
}
