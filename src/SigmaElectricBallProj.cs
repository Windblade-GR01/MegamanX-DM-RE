namespace MMXOnline;

public class SigmaElectricBallProj : Projectile
{
	public int numHits = 0;
	public SigmaElectricBallProj(Weapon weapon, Point pos, float angle, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 2f, player, "sigma2_ball", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 275;
		destroyOnHit = false;
		maxTime = 0.4f;
		vel = Point.createFromAngle(angle).times(200f);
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
				if (damager.damage > 1) {
					updateDamager(1, 0);
				}
			}
			if (numHits == 2) {
				updateDamager(1, 0);
				destroySelf();
			}
		}
}
}
