namespace MMXOnline;

public class VoltCSuckProj : Projectile
{
	private Player player;

	public VoltCatfish vc;

	public VoltCSuckProj(Weapon weapon, Point pos, int xDir, VoltCatfish vc, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "voltc_proj_suck", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 353;
		setIndestructableProperties();
		this.player = player;
		this.vc = vc;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && !(vc.state is VoltCSuckState))
		{
			destroySelf();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is VoltCTriadThunderProj ttp && ttp.ownedByLocalPlayer && ttp.owner == base.owner)
		{
			ttp.moveToPos(vc.getFirstPOIOrDefault(), 150f);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (vc != null && damagable is Character chr && chr.ownedByLocalPlayer && !chr.isImmuneToKnockback())
		{
			chr.moveToPos(vc.getFirstPOIOrDefault(), 150f);
		}
	}
}
