namespace MMXOnline;

public class BCrabBubbleSplashProj : Projectile
{
	private bool once;

	private int num;

	private int type;

	public BCrabBubbleSplashProj(Weapon weapon, Point pos, int xDir, int num, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "bcrab_bubble_ring_start", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 304;
		this.num = num;
		this.type = type;
		fadeSprite = "bcrab_bubble_ring_poof";
		destroyOnHit = false;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (type == 1 && once)
		{
			vel.y -= Global.spf * 500f;
			speed = vel.magnitude;
			if (vel.y < -150f)
			{
				vel.y = -150f;
			}
		}
		if (isAnimOver() && !once)
		{
			once = true;
			changeSprite("bcrab_bubble_ring", resetFrame: true);
			if (type == 0)
			{
				vel = new Point(xDir * 200, Helpers.randomRange((num == 0) ? (-25) : (-50), 0));
			}
			else
			{
				vel = new Point(xDir * 150, 0f);
			}
			speed = vel.magnitude;
			maxDistance = 150f;
			updateDamager(2f);
			destroyOnHit = true;
		}
	}
}
