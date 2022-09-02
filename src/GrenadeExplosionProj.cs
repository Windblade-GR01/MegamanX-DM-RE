namespace MMXOnline;

public class GrenadeExplosionProj : Projectile
{
	public IDamagable directHit;

	public int directHitXDir;

	public GrenadeExplosionProj(Weapon weapon, Point pos, int xDir, Player player, IDamagable directHit, int directHitXDir, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 3f, player, "axl_grenade_explosion2", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		base.xDir = xDir;
		this.directHit = directHit;
		this.directHitXDir = directHitXDir;
		destroyOnHit = false;
		projId = 158;
		playSound("grenadeExplode");
		shouldShieldBlock = false;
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
		if (damagable is Character character)
		{
			bool num = directHit == character;
			int directHitXDir = this.directHitXDir;
			bool isSelf = character == attacker.character;
			Point victimCenter = character.getCenterPos();
			Point bombCenter = pos;
			if (num)
			{
				bombCenter.x = victimCenter.x - (float)(directHitXDir * 5);
			}
			Point dirTo = bombCenter.directionTo(victimCenter);
			float distFactor = Helpers.clamp01(1f - bombCenter.distanceTo(victimCenter) / 60f);
			if (isSelf)
			{
				character.vel.y += dirTo.y * 10f * distFactor;
			}
			else
			{
				character.vel.y = dirTo.y * 10f * distFactor;
			}
			if (character == attacker.character)
			{
				character.xSwingVel += dirTo.x * 10f * distFactor;
				float damage = damager.damage;
				if (character.isWhiteAxl())
				{
					damage = 0f;
				}
				return new DamagerMessage
				{
					damage = damage,
					flinch = 0
				};
			}
			character.xPushVel = dirTo.x * 10f * distFactor;
		}
		return null;
	}
}
