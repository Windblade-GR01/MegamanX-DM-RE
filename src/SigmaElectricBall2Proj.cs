namespace MMXOnline;

public class SigmaElectricBall2Proj : Projectile
{
	
	public int numHits = 0;
	public SigmaElectricBall2Proj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 4f, player, "sigma2_ball2", 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 276;
		destroyOnHit = false;
		maxTime = 0.4f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
	public override void onHitDamagable(IDamagable damagable) {
		
		base.onHitDamagable(damagable);

		if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId)) {
			if (damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) &&
				damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
			) {
				numHits++;
				if (damager.damage > 2) {
					updateDamager(3, 4);
				}
			}
			if (numHits == 2) {
			updateDamager(2, 4);
			}
			if (numHits == 3) {
				destroySelf();
			}
		}
	}
}

