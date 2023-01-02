namespace MMXOnline;

public class VelGFireProj : Projectile
{
	public VelGFireProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 125f, 1f, player, "velg_proj_fire", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 271;
		maxTime = 1f;
		vel.y = 200f;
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
			if (isUnderwater())
			{
				destroySelf();
			}
			else if (MathF.Abs(vel.y) < 600f)
			{
				vel.y -= Global.spf * 600f;
			}
		}
	}
}
