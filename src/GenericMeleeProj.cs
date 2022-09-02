namespace MMXOnline;

public class GenericMeleeProj : Projectile
{
	public GenericMeleeProj(Weapon weapon, Point pos, ProjIds projId, Player player, float damage, int flinch, float hitCooldown)
		: base(weapon, pos, 1, 0f, 2f, player, "empty", 0, 0.25f, null, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		shouldVortexSuck = false;
		shouldShieldBlock = false;
		base.projId = (int)projId;
		damager.damage = damage;
		damager.flinch = flinch;
		damager.hitCooldown = hitCooldown;
	}

	public override void update()
	{
		base.update();
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (projId == 102 && base.owner.character?.charState is Hyouretsuzan hyouretsuzanState)
		{
			hyouretsuzanState.quakeBlazerExplode(hitGround: false);
		}
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		if (isZSaber())
		{
			Point hitPoint = (damagable as Actor).getCenterPos();
			Collider hitbox = getGlobalCollider();
			Collider collider = (damagable as Actor).collider;
			if (hitbox != null)
			{
				_ = hitbox.shape;
				if (collider != null)
				{
					_ = collider.shape;
					Point hitboxCenter = hitbox.shape.getRect().center();
					Point hitCenter = collider.shape.getRect().center();
					hitPoint = new Point((hitboxCenter.x + hitCenter.x) * 0.5f, (hitboxCenter.y + hitCenter.y) * 0.5f);
				}
			}
			string swordSparkSprite = ((projId == 85) ? "sword_sparks_horizontal" : "sword_sparks_angled");
			new Anim(hitPoint, swordSparkSprite, 1, Global.level.mainPlayer.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
		}
		return null;
	}

	public bool isZSaber()
	{
		if (projId != 84 && projId != 86 && projId != 89 && projId != 88 && projId != 87 && projId != 90 && projId != 91)
		{
			return projId == 92;
		}
		return true;
	}
}
