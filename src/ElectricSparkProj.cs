namespace MMXOnline;

public class ElectricSparkProj : Projectile
{
	public int type;

	public bool split;

	public ElectricSparkProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 2f, player, "electric_spark", 4, 0.33f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 20;
		maxTime = 1.2f;
		if (vel.HasValue)
		{
			maxTime = 0.4f;
		}
		fadeSprite = "electric_spark_fade";
		this.type = type;
		if (vel.HasValue)
		{
			base.vel = vel.Value;
		}
		reflectable = true;
		nonReflectableByFlameBurner = true;
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (!ownedByLocalPlayer || !other.gameObject.collider.isClimbable || split || type != 0)
		{
			return;
		}
		Point? normal = other?.hitData?.normal;
		if (normal.HasValue)
		{
			if (normal.Value.x == 0f)
			{
				normal = new Point(-1f, 0f);
			}
			normal = normal.Value.leftNormal();
			Point normal2 = normal.Value;
			normal2.multiply(getSpeed() * 3f);
			destroySelf(fadeSprite);
			split = true;
			new ElectricSparkProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), normal2, rpc: true);
			new ElectricSparkProj(weapon, pos.clone(), xDir, damager.owner, 1, Global.level.mainPlayer.getNextActorNetId(), normal2.times(-1f), rpc: true);
		}
		else
		{
			normal = new Point(0f, 1f);
		}
	}
}
