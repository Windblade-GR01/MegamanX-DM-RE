namespace MMXOnline;

public class UPParryMeleeProj : Projectile
{
	public UPParryMeleeProj(Weapon weapon, Point pos, int xDir, float damage, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, damage, player, "mmx_unpo_parry_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 87;
		setIndestructableProperties();
		maxTime = 0.25f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		new Anim(pos.addxy(-10f, 0f), "explosion", xDir, null, destroyOnEnd: true);
		new Anim(pos.addxy(10f, 0f), "explosion", xDir, null, destroyOnEnd: true);
	}
}
