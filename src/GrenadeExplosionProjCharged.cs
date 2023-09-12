namespace MMXOnline;

public class GrenadeExplosionProjCharged : Projectile
{
	public IDamagable directHit;

	public int directHitXDir;

	public GrenadeExplosionProjCharged(Weapon weapon, Point pos, int xDir, Player player, float angle, IDamagable directHit, int directHitXDir, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 3f, player, "axl_rocket_explosion", 13, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		base.xDir = xDir;
		base.angle = angle;
		this.directHit = directHit;
		this.directHitXDir = directHitXDir;
		destroyOnHit = false;
		playSound("rocketExplode");
		projId = (int)ProjIds.ExplosionSplash;
		shouldShieldBlock = false;

		if (player.character != null && player.character.isWhiteAxl())
		{
			damager.damage = 3f;
		}
		if (ownedByLocalPlayer)
		{
			rpcCreate(pos, base.owner, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (isAnimOver())
		{
			destroySelf();
		}
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		if (damagable is Character character) {
			bool num = directHit == character;
			int directHitXDir = this.directHitXDir;
			float ownAxlFactor = 1f;
			if (character == attacker.character && !character.grounded) {
				ownAxlFactor = 1.5f;
				if (character.ctfFlag != null) {
					return null;
				}
			}
			Point victimCenter = character.getCenterPos();
			Point bombCenter = pos;
			if (num) {
				bombCenter.x = victimCenter.x - (float)(directHitXDir * 5);
			}
			Point dirTo = bombCenter.directionTo(victimCenter);
			float distFactor = Helpers.clamp01(1f - bombCenter.distanceTo(victimCenter) / 60f);
			character.vel.y = dirTo.y * 25f * distFactor * ownAxlFactor;
			if (character == attacker.character)
			{
				character.xSwingVel = dirTo.x * 12f * distFactor * ownAxlFactor;
				float damage = damager.damage - 1;
				return new DamagerMessage
				{
					damage = damage,
					flinch = 0
				};
			}
			character.xPushVel = dirTo.x * 12f * distFactor * ownAxlFactor;
		}
		return null;
	}
}
