namespace MMXOnline;

public class SigmaSlashProj : Projectile
{
	public SigmaSlashProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, float damage = 6f, int flinch = 26, bool rpc = false)
		: base(weapon, pos, xDir, 0f, damage, player, "sigma_proj_slash", flinch, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = false;
		destroyOnHit = false;
		shouldShieldBlock = false;
		setIndestructableProperties();
		maxTime = 0.1f;
		projId = 233;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (base.owner?.character != null)
		{
			incPos(base.owner.character.deltaPos);
		}
	}
}
