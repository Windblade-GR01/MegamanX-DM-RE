namespace MMXOnline;

public class StormEEggProj : Projectile
{
	public StormEEggProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 100f, 2f, player, "storme_proj_egg", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 260;
		maxTime = 0.675f;
		useGravity = true;
		vel.y = -100f;
		base.collider.wallOnly = true;
		fadeSound = "explosion";
		fadeSprite = "explosion";
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer && !(time > maxTime))
		{
			StormEBirdWeapon stormEBirdWeapon = new StormEBirdWeapon();
			new StormEBirdProj(stormEBirdWeapon, pos, xDir, new Point(-1.25f * (float)xDir, -1f), new Point(xDir, 0.1f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new StormEBirdProj(stormEBirdWeapon, pos, xDir, new Point(-1.25f * (float)xDir, 1f), new Point((float)xDir * 0.85f, -0.05f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new StormEBirdProj(stormEBirdWeapon, pos, xDir, new Point(1.25f * (float)xDir, -1f), new Point((float)xDir * 0.85f, 0.05f), base.owner, base.owner.getNextActorNetId(), rpc: true);
			new StormEBirdProj(stormEBirdWeapon, pos, xDir, new Point(1.25f * (float)xDir, 1f), new Point(xDir, -0.125f), base.owner, base.owner.getNextActorNetId(), rpc: true);
		}
	}
}
