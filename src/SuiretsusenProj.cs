namespace MMXOnline;

public class SuiretsusenProj : Projectile
{
	public SuiretsusenProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 200f, 6f, player, "spear_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 132;
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		//reflectableByFlameBurner = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (isAnimOver())
		{
			destroySelf();
		}
	}
}
