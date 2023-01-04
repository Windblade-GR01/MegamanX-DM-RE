namespace MMXOnline;

public class QuakeBlazerExplosionProj : Projectile
{
	public QuakeBlazerExplosionProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "quakeblazer_explosion", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		projId = 112;
		shouldShieldBlock = false;
		xScale = 1f;
		yScale = 1f;
		if (sendRpc)
		{
			rpcCreate(pos, base.owner, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		if (ownedByLocalPlayer)
		{
			float velMag = 75f;
			new QuakeBlazerFlamePart(weapon, pos.addxy(0f, -10f).addRand(5, 5), xDir, new Point(0f - velMag, 0f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new QuakeBlazerFlamePart(weapon, pos.addxy(0f, -10f).addRand(5, 5), xDir, new Point(velMag, 0f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new QuakeBlazerFlamePart(weapon, pos.addxy(0f, 0f).addRand(5, 5), xDir, new Point(0f, 0f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new QuakeBlazerFlamePart(weapon, pos.addxy(0f, 10f).addRand(5, 5), xDir, new Point(0f - velMag, 0f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new QuakeBlazerFlamePart(weapon, pos.addxy(0f, 10f).addRand(5, 5), xDir, new Point(velMag, 0f), base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isAnimOver())
		{
			destroySelf();
		}
	}
}
