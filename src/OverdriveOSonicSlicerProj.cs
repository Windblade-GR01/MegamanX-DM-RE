namespace MMXOnline;

public class OverdriveOSonicSlicerProj : Projectile
{
	private bool once;

	public OverdriveOSonicSlicerProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "overdriveo_slicer_start", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 329;
		maxTime = 0.5f;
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
		if (ownedByLocalPlayer && sprite.isAnimOver() && !once)
		{
			once = true;
			changeSprite("overdriveo_slicer", resetFrame: true);
			vel = new Point(xDir * 350, 0f);
		}
	}
}
