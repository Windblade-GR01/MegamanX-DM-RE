namespace MMXOnline;

public class PlasmaGunProj : Projectile
{
	private Player player;

	private float dist;

	public PlasmaGunProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 600f, 2f, player, "plasmagun_proj", 4, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = (int)ProjIds.PlasmaGun;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		destroyOnHit = false;
		maxTime = 0.125f;
		this.player = player;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		flinchOnGuard = false;
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && player.character != null)
		{
			dist += speed * Global.spf;
			Character c = player.character;
			Point newPos = c.getAxlBulletPos().add(c.getAxlBulletDir().times(dist));
			changePos(newPos);
		}
	}
}
