namespace MMXOnline;

public class VulcanProj : Projectile
{
	public int numHits = 0;

	public VulcanProj(Vulcan weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, (weapon.type == 1) ? 600 : 500, 1f, player, weapon.projSprite, 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 149;
		maxTime = 0.25f;
		destroyOnHit = true;
		reflectable = true;
		reflectableByFlameBurner = true;
		if (weapon.type == 1)
		{
			maxTime = 0.3f;
			destroyOnHit = false;
			damager.hitCooldown = 0.2f;
			damager.damage = 2f;
			projId = 150;
		}
		else if (weapon.type == 2)
		{
			maxTime = 0.2125f;
			int rand = 0;
			if (player?.character != null)
			{
				rand = player.character.buckshotDanceNum % 3;
				player.character.buckshotDanceNum++;
			}
			float angle = 0f;
			if (rand == 0)
			{
				angle = 0f;
			}
			if (rand == 1)
			{
				angle = -20f;
			}
			if (rand == 2)
			{
				angle = 20f;
			}
			if (xDir == -1)
			{
				angle += 180f;
			}
			vel = Point.createFromAngle(angle).times(speed);
			projId = 151;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}

		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime /= 2f;
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		if (projId != (int)ProjIds.DistanceNeedler || !ownedByLocalPlayer) {
			return;
		}
		if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId)) {
			if (damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) &&
				damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
			) {
				numHits++;
				if (damager.damage > 1) {
					updateDamager(1, 0);
				}
			}
			if (numHits >= 2) {
				destroySelf();
			}
		}
	}

	public override void update()
	{
		base.update();
	}
}
