namespace MMXOnline;

public class SniperMissileExplosionProj : Projectile
{
	public IDamagable directHit;

	public int directHitXDir;

	public SniperMissileExplosionProj(Weapon weapon, Point pos, int xDir, float damage, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, damage, player, "axl_grenade_explosion2", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		base.xDir = xDir;
		destroyOnHit = false;
		projId = 215;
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
		if (ownedByLocalPlayer && isAnimOver())
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer && base.owner?.character != null)
		{
			base.owner.character.sniperMissileProj = null;
		}
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		if (damagable is Character character)
		{
			bool num = directHit == character;
			int directHitXDir = this.directHitXDir;
			float ownAxlFactor = 1f;
			Point victimCenter = character.getCenterPos();
			Point bombCenter = pos;
			if (num)
			{
				bombCenter.x = victimCenter.x - (float)(directHitXDir * 5);
			}
			Point dirTo = bombCenter.directionTo(victimCenter);
			float distFactor = Helpers.clamp01(1f - bombCenter.distanceTo(victimCenter) / 60f);
			character.vel.y = dirTo.y * 25f * distFactor * ownAxlFactor;
			if (character == attacker.character)
			{
				character.xSwingVel = dirTo.x * 12f * distFactor * ownAxlFactor;
				float damage = damager.damage;
				if (character.isWhiteAxl())
				{
					damage /= 2;
					if (!Global.level.isHyperDM()) damage = 0f;
				}
				return new DamagerMessage
				{
					damage = damage,
					flinch = 0
				};
			}
			character.xPushVel = dirTo.x * 25f * distFactor * ownAxlFactor;
		}
		return null;
	}
}
