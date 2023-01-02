namespace MMXOnline;

public class FrostShieldProjAir : Projectile
{
	public FrostShieldProjAir(Weapon weapon, Point pos, int xDir, float xVel, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 100f, 0f, player, "frostshield_air", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 3f;
		projId = 69;
		useGravity = true;
		destroyOnHit = false;
		base.collider.wallOnly = true;
		vel = new Point((0f - xVel) * 0.5f, -150f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			CollideData wall = Global.level.checkCollisionActor(this, vel.x * Global.spf, vel.y * Global.spf, vel);
			if (wall != null && wall.gameObject is Wall)
			{
				vel.x *= -1f;
			}
			if (grounded)
			{
				destroySelf();
				new FrostShieldProjGround(weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true);
			}
		}
	}
}
