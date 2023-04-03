namespace MMXOnline;

public class SilkShotProj : Projectile
{
	private bool splitOnce;

	public SilkShotProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 1f, player, "silkshot_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "explosion";
		fadeSound = "explosion";
		useGravity = true;
		reflectableByFlameBurner = true;
		vel.y = -100f;
		projId = 31;
		healAmount = 2;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		base.frameSpeed = 0f;
		base.frameIndex = Helpers.randomRange(0, sprite.frames.Count - 1);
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
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(-1f, -1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(-1f, 1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(1f, -1f), damager.owner.getNextActorNetId(), rpc: true);
			new SilkShotProjShrapnel(weapon, pos, xDir, damager.owner, 0, new Point(1f, 1f), damager.owner.getNextActorNetId(), rpc: true);
		}
	}
}
