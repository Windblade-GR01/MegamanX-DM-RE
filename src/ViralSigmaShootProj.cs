namespace MMXOnline;

public class ViralSigmaShootProj : Projectile
{
	private MechaniloidWeapon mechaniloidWeapon;

	public ViralSigmaShootProj(MechaniloidWeapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "sigma2_viral_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 283;
		destroyOnHit = true;
		vel = new Point(150 * xDir, 250f);
		maxTime = 0.5f;
		mechaniloidWeapon = weapon;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer && (time < maxTime || mechaniloidWeapon.mechaniloidType == MechaniloidType.Bird || mechaniloidWeapon.mechaniloidType == MechaniloidType.Fish))
		{
			Actor mechaniloid = null;
			mechaniloid = ((mechaniloidWeapon.mechaniloidType != MechaniloidType.Bird) ? ((Actor)new Mechaniloid(pos, base.owner, xDir, mechaniloidWeapon, mechaniloidWeapon.mechaniloidType, base.owner.getNextActorNetId(), ownedByLocalPlayer: true, rpc: true)) : ((Actor)new BirdMechaniloidProj(weapon, pos, xDir, base.owner, base.owner.getNextActorNetId(), rpc: true)));
			base.owner.mechaniloids.Add(mechaniloid);
			if (base.owner.mechaniloids.Count > 3)
			{
				base.owner.mechaniloids[0].destroySelf();
			}
		}
	}

	public override void update()
	{
		base.update();
	}
}
