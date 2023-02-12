namespace MMXOnline;

public class MK2NapalmProj : Projectile
{
	private float flameCreateTime = 1f;

	public MK2NapalmProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 100f, 1f, player, "napalm2_proj", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1f;
		projId = 179;
		useGravity = true;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}

		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime *= 0.75f;
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		flameCreateTime += Global.spf;
		if (flameCreateTime > 0.1f)
		{
			flameCreateTime = 0f;
			new MK2NapalmFlame(weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
		CollideData hit = Global.level.checkCollisionActor(this, vel.x * Global.spf, 0f);
		if (hit?.gameObject is Wall && hit != null)
		{
			HitData hitData = hit.hitData;
			if (hitData != null && hitData.normal.HasValue && !hit.hitData.normal.Value.isAngled())
			{
				new MK2NapalmWallProj(weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true);
				destroySelf();
				return;
			}
		}
		if (isUnderwater())
		{
			destroySelf();
		}
	}
}
