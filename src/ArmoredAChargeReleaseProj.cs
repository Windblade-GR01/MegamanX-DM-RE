namespace MMXOnline;

public class ArmoredAChargeReleaseProj : Projectile
{
	public ArmoredAChargeReleaseProj(Weapon weapon, Point pos, int xDir, Point vel, float damage, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 4f, player, "armoreda_proj_release", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 250;
		maxTime = 0.4f;
		damager.damage = damage;
		base.vel = vel.times(speed);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
