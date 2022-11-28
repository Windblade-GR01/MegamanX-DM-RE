namespace MMXOnline;

public class HadoukenProj : Projectile
{
	public HadoukenProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 1000f, player, "hadouken", 26, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "hadouken_fade";
		reflectable = true;
		destroyOnHit = false;
		projId = 76;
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
