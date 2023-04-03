using System;

namespace MMXOnline;

public class SpeedBurnerProjWater : Projectile
{
	private float initY;

	private float offsetTime;

	private float smokeTime;

	public SpeedBurnerProjWater(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 275f, 1f, player, "speedburner_underwater", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.6f;
		projId = 44;
		reflectableByFlameBurner = true;
		initY = pos.y;
		if (type == 1)
		{
			offsetTime = (float)Math.PI / 2f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		smokeTime += Global.spf;
		if (smokeTime > 0.1f)
		{
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", xDir, null, destroyOnEnd: true);
		}
		float y = initY + MathF.Sin((Global.level.time + offsetTime) * 10f) * 15f;
		changePos(new Point(pos.x, y));
	}
}
