namespace MMXOnline;

public class HadoukenProj : Projectile
{
	public HadoukenProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 3, player, "hadouken", 26, 1, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "hadouken_fade";
		reflectable = true;
		nonReflectableByFlameBurner = true;
		//destroyOnHit = false;
		projId = 79;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if ((double)time > 0.4)
		{
			destroySelf(fadeSprite);
		}
	}
}
