namespace MMXOnline;

public class NeonTRaySplasherProj : Projectile
{
	private int shootNum;

	private bool isHanging;

	public NeonTRaySplasherProj(Weapon weapon, Point pos, int xDir, int shootNum, bool isHanging, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "neont_projectile_start", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 364;
		maxTime = 0.875f;
		this.shootNum = shootNum;
		this.isHanging = isHanging;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		playSound("neontRaySplasher", forcePlay: false, sendRpc: true);

	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer || !sprite.name.EndsWith("start") || !isAnimOver())
		{
			return;
		}
		if (!isHanging)
		{
			if (shootNum % 3 == 0)
			{
				vel = new Point(xDir * 250, 0f);
			}
			else if (shootNum % 3 == 1)
			{
				vel = new Point(xDir * 240, 50f);
			}
			else if (shootNum % 3 == 2)
			{
				vel = new Point(xDir * 240, -50f);
			}
		}
		else if (shootNum % 3 == 0)
		{
			vel = new Point(xDir * 250, -50f);
		}
		else if (shootNum % 3 == 1)
		{
			vel = new Point(xDir * 229, 100f);
		}
		else if (shootNum % 3 == 2)
		{
			vel = new Point(xDir * 150, 200f);
		}
		changeSprite("neont_projectile", resetFrame: true);
	}
}
