namespace MMXOnline;

public class VoltCUpBeamProj : Projectile
{
	public VoltCUpBeamProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, "voltc_proj_thunder_small", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 353;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (type == 0)
		{
			vel = new Point(0f, -150f);
			maxTime = 0.675f;
		}
		else
		{
			vel = new Point(0f, 450f);
			maxTime = 0.25f;
			projId = 354;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			if (base.loopCount >= 2 && sprite.name == "voltc_proj_thunder_small")
			{
				changeSprite("voltc_proj_thunder_medium", resetFrame: true);
			}
			else if (base.loopCount >= 2 && sprite.name == "voltc_proj_thunder_medium")
			{
				changeSprite("voltc_proj_thunder_big", resetFrame: true);
			}
		}
	}
}
