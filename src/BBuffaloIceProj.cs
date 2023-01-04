namespace MMXOnline;

public class BBuffaloIceProj : Projectile
{
	public BBuffaloIceProj(Weapon weapon, Point pos, int xDir, Point unitDir, float speedModifier, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 150f, 3f, player, "bbuffalo_proj_iceball", 26, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 335;
		maxTime = 1.5f;
		useGravity = true;
		vel = new Point(unitDir.x * 200f * speedModifier, unitDir.y * 250f * speedModifier);
		base.collider.wallOnly = true;
		destroyOnHit = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		if (ownedByLocalPlayer && checkCollision(0f, 0f) != null)
		{
			destroySelf();
			Anim.createGibEffect("bbuffalo_proj_ice_gibs", getCenterPos(), base.owner, GibPattern.Radial, 100f, 200f, 0f, 25f, sendRpc: true);
			playSound("iceBreak", forcePlay: false, sendRpc: true);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			Point hitNormal = other.getNormalSafe();
			destroySelf();
			new BBuffaloIceProjGround(weapon, other.getHitPointSafe(), hitNormal.angle, base.owner, base.owner.getNextActorNetId(), sendRpc: true);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (ownedByLocalPlayer)
		{
			destroySelf();
			Anim.createGibEffect("bbuffalo_proj_ice_gibs", getCenterPos(), base.owner, GibPattern.Radial, 100f, 200f, 0f, 25f, sendRpc: true);
			playSound("iceBreak", forcePlay: false, sendRpc: true);
		}
	}
}
