using System;

namespace MMXOnline;

public class MechBusterProj2 : Projectile
{
	private int type;

	private float startY;

	public MechBusterProj2(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 4f, player, "goliath_proj2", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.75f;
		projId = 167;
		startY = pos.y;
		this.type = type;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		if (ownedByLocalPlayer)
		{
			base.update();
			float offsetY = ((type != 0) ? (25f * MathF.Sin((float)Math.PI + Global.time * 10f)) : (25f * MathF.Sin(Global.time * 10f)));
			changePos(new Point(pos.x, startY + offsetY));
		}
	}
}
