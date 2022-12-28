namespace MMXOnline;

public class LaunchOMissile : Projectile
{
	public float smokeTime;

	LaunchOctopus octopusOwner;

	public bool reducedCount = false;

	public LaunchOMissile(Weapon weapon, Point pos, int xDir, Player player, Point unitVel, ushort netProjId, bool rpc = false
		, LaunchOctopus octopusOwner = null)
		: base(weapon, pos, xDir, 100f, 3f, player, "launcho_proj_missile", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		this.octopusOwner = octopusOwner;
		projId = 233;
		maxTime = 0.75f;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		vel = unitVel.times(speed);
		vel.x *= xDir;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (MathF.Abs(vel.x) < 300f)
		{
			vel.x += Global.spf * 300f * (float)xDir;
		}
		smokeTime += Global.spf;
		if ((double)smokeTime > 0.2)
		{
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", 1, null, destroyOnEnd: true);
		}
	}

	public override void onDestroy()
	{
		if (octopusOwner != null && !reducedCount) {
			octopusOwner.totalMisiles--;
			reducedCount = true;
		}
		base.onDestroy();
	}
}
