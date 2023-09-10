namespace MMXOnline;

public class MorphMCScrapProj : Projectile
{
	private bool isSuck;

	private MorphMothCocoon mmCocoon;

	public MorphMCScrapProj(Weapon weapon, Point pos, int xDir, Point vel, float maxTime, bool isSuck, MorphMothCocoon mmCocoon, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "morphmc_scrap_proj", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 319;
		base.maxTime = maxTime;
		base.vel = vel;
		speed = vel.magnitude;
		this.isSuck = isSuck;
		this.mmCocoon = mmCocoon;
		destroyOnHit = true;
		base.frameIndex = Helpers.randomRange(0, sprite.frames.Count - 1);
		base.frameSpeed = 0f;
		useGravity = !isSuck;
		healAmount = 1;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isSuck)
		{
			vel = pos.directionToNorm(mmCocoon.getCenterPos()).times(speed);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && isSuck && mmCocoon != null && ownedByLocalPlayer && mmCocoon.ownedByLocalPlayer && other.gameObject == mmCocoon)
		{
			//mmCocoon.absorbScrap();
			mmCocoon.addFixedAmmo(1f);
			destroySelf();
		}
	}
}
