namespace MMXOnline;

public class ElectricSparkProjCharged : Projectile
{
	public int numHits = 0;

	public ElectricSparkProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 450f, 4f, player, "electric_spark_charge", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 21;
		maxTime = 0.225f;
		destroyOnHit = false;
		shouldShieldBlock = false;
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
					updateDamager(2, 13);
				}
			}
			if (numHits >= 2) {
				destroySelf();
			}
		}
	}
}
