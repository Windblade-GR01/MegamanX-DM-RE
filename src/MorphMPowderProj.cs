namespace MMXOnline;

public class MorphMPowderProj : Projectile
{
	public float sparkleTime;

	public MorphMPowderProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "morphm_sparkles", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 296;
		maxTime = 1f;
		vel = new Point(0f, 100f);
		healAmount = 1;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05)
		{
			sparkleTime = 0f;
			new Anim(pos, "morphm_sparkles_fade", 1, null, destroyOnEnd: true);
		}
	}
}
