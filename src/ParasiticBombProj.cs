namespace MMXOnline;

public class ParasiticBombProj : Projectile
{
	public Character host;

	public ParasiticBombProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 0f, player, "parasitebomb", 0, 1.25f, netProjId, player.ownedByLocalPlayer)
	{
		base.weapon = weapon;
		maxTime = 0.6f;
		projId = 52;
		destroyOnHit = true;
		shouldShieldBlock = true;
		reflectableByFlameBurner = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Global.sprites["parasitebomb_light"].draw(MathF.Round((float)Global.frameCount * 0.25f) % 4, pos.x + x, pos.y + y, 1, 1, null, 1f, 1f, 1f, zIndex);
	}
}
