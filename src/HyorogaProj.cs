namespace MMXOnline;

public class HyorogaProj : Projectile
{
	public HyorogaProj(Weapon weapon, Point pos, Point vel, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "hyoroga_proj", 13, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 129;
		destroyOnHit = true;
		base.vel = vel.times(250f);
		maxTime = 0.4f;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void onDestroy()
	{
		base.onDestroy();
		playSound("iceBreak");
		Anim.createGibEffect("hyoroga_proj_pieces", getCenterPos(), base.owner);
	}
}
