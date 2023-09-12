namespace MMXOnline;

public class ChillPIceStatueProj : Projectile, IDamagable
{
	public float health = 8f;

	public float maxHealth = 8f;

	public ChillPIceStatueProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "chillp_proj_statue", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 243;
		fadeSound = "iceBreak";
		shouldShieldBlock = false;
		destroyOnHit = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			if (sprite.frameIndex == sprite.frames.Count - 1)
			{
				damager.damage = 3f;
			}
		}
		else if (sprite.isAnimOver())
		{
			useGravity = true;
			base.collider.wallOnly = true;
			//damager.flinch = 26;
			damager.damage = 3f;
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (other.gameObject is Wall)
		{
			HitData hitData = other.hitData;
			if (hitData != null && hitData.normal.HasValue && other.hitData.normal.Value.isSideways() && !deltaPos.isZero() && MathF.Abs(deltaPos.x) > 0.1f)
			{
				destroySelf();
				return;
			}
		}
		if (other.gameObject is ChillPenguin cp && cp.isSlidingAndCanDamage() && cp.player == base.owner)
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		breakFreeze(base.owner, pos.addxy(0f, -16f));
		base.owner.iceStatues.RemoveAll((ChillPIceStatueProj i) => i == this);
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		health -= damage;
		if (health <= 0f)
		{
			destroySelf();
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return base.owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
