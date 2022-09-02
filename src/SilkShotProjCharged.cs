namespace MMXOnline;

public class SilkShotProjCharged : Projectile
{
	private bool splitOnce;

	public SilkShotProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 4f, player, "silkshot_proj_charged", 26, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "explosion";
		fadeSound = "silkShotChargedExplosion";
		useGravity = true;
		vel.y = -100f;
		projId = 32;
		healAmount = 6;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer)
		{
			split();
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (ownedByLocalPlayer)
		{
			split();
		}
		base.onHitDamagable(damagable);
	}

	public void split()
	{
		if (!splitOnce)
		{
			splitOnce = true;
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 1, new Point(-1f, -1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 1, new Point(-1f, 1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 1, new Point(1f, -1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 1, new Point(1f, 1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(-1f, 0f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(-1f, 0f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(0f, -1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(0f, 1f), damager.owner.getNextActorNetId(), rpc: true);
		}
	}
}
