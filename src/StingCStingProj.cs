namespace MMXOnline;

public class StingCStingProj : Projectile
{
	public StingCStingProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "stingc_proj_csting", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 258;
		maxTime = 0.75f;
		base.frameSpeed = 0f;
		if (type == 0)
		{
			vel = new Point(0f, 250f);
		}
		switch (type)
		{
		case 1:
			base.frameIndex = 1;
			vel = new Point(125 * xDir, 250f);
				damager.damage = 1f;
			break;
		case 2:
			base.frameIndex = 2;
			vel = new Point(250 * xDir, 250f);
				damager.damage = 1f;
			break;
		case 3:
			base.frameIndex = 3;
			vel = new Point(250 * xDir, 100f);
			break;
		case 4:
			base.frameIndex = 4;
			vel = new Point(250 * xDir, 0f);
				damager.damage = 1f;
			break;
		case 5:
			base.frameIndex = 5;
			vel = new Point(250 * xDir, -100f);
				damager.damage = 1f;
			break;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
