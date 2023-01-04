namespace MMXOnline;

public class MechChainProj : Projectile
{
	public MechChainProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "kangaroo_chain_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 165;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		removeRenderEffect(RenderEffectType.RedShadow);
		removeRenderEffect(RenderEffectType.BlueShadow);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		if (ownedByLocalPlayer)
		{
			base.update();
		}
	}

	public override void onHitWall(CollideData other)
	{
		_ = ownedByLocalPlayer;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
	}
}
