namespace MMXOnline;

public class CrystalHunterProj : Projectile
{
	public CrystalHunterProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 0f, player, "crystalhunter_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.6f;
		useGravity = true;
		destroyOnHit = true;
		reflectable = true;
		reflectableByFlameBurner = true;
		gravityModifier = 0.4f;
		projId = 27;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		_ = ownedByLocalPlayer;
	}
}
