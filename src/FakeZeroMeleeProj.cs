namespace MMXOnline;

public class FakeZeroMeleeProj : Projectile
{
	public FakeZeroMeleeProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "fakezero_run_sword", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 312;
		setIndestructableProperties();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (deltaPos.magnitude > 250f * Global.spf)
		{
			damager.damage = 6f;
			damager.flinch = 26;
		}
		else if (deltaPos.magnitude <= 250f * Global.spf && deltaPos.magnitude > 150f * Global.spf)
		{
			damager.damage = 4f;
			damager.flinch = 13;
		}
		else
		{
			damager.damage = 2f;
			damager.flinch = 0;
		}
	}
}
