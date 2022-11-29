namespace MMXOnline;

public class SonicSlicerProjCharged : Projectile
{
	public Point dest;

	public bool fall;

	public SonicSlicerProjCharged(Weapon weapon, Point pos, int num, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 300f, 4f, player, "sonicslicer_charged", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "sonicslicer_charged_fade";
		maxTime = 0.75f;
		projId = 38;
		destroyOnHit = true;
		if (num == 0)
		{
			dest = pos.addxy(-60f, -100f);
		}
		if (num == 1)
		{
			dest = pos.addxy(-30f, -100f);
		}
		if (num == 2)
		{
			dest = pos.addxy(0f, -100f);
		}
		if (num == 3)
		{
			dest = pos.addxy(30f, -100f);
		}
		if (num == 4)
		{
			dest = pos.addxy(60f, -100f);
		}
		vel.x = 0f;
		vel.y = -500f;
		useGravity = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, 1);
		}
	}

	public override void update()
	{
		base.update();
		vel.y += Global.spf * Global.level.gravity;
		if (!fall)
		{
			float x = Helpers.lerp(pos.x, dest.x, Global.spf * 10f);
			changePos(new Point(x, pos.y));
			if (vel.y > 0f)
			{
				fall = true;
				yDir = -1;
			}
		}
	}
}
