namespace MMXOnline;

public class SniperMissileProj : Projectile, IDamagable
{
	public Character target;

	public float health = 3f;

	public float maxHealth = 3f;

	public float blinkTime;

	public float maxBlinkTime = 1f;

	private float? holdStartAngle;

	private const float maxTimeConst = 5f;

	private float turnSpeed = 1f;

	public SniperMissileProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 150f, 0f, player, "snipermissile_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 5f;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			maxTime = 10f;
			if (!Global.level.isHyperDM()) health = 6f;
			speed *= 1.5f;
			turnSpeed = 2f;
		}
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		projId = 215;
		xScale = 0.75f;
		yScale = 0.75f;
		blinkTime = maxBlinkTime;
		updateAngle();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public void updateVel()
	{
		vel.x = Helpers.cosd(base.angle.Value) * speed;
		vel.y = Helpers.sind(base.angle.Value) * speed;
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		speed += Global.spf * 25f;
		if (blinkTime > 0f)
		{
			blinkTime -= Global.spf;
			if (blinkTime < 0f)
			{
				blinkTime = maxBlinkTime * (1f - time / maxTime);
				addRenderEffect(RenderEffectType.Hit, 0.05f, 0.05f);
			}
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (base.owner.isMainPlayer && time > 0.25f)
		{
			if (Options.main.axlAimMode == 2)
			{
				if (pos.distanceTo(base.owner.axlCursorWorldPos) > 25f)
				{
					float destAngle = pos.directionToNorm(base.owner.axlCursorWorldPos).angle;
					if (MathF.Abs(base.angle.Value - destAngle) > 3f)
					{
						base.angle = Helpers.moveAngle(base.angle.Value, destAngle, Global.spf * 200f * turnSpeed);
					}
				}
				updateVel();
			}
			else if (base.owner.input.isHeld("up", base.owner))
			{
				int sign = -1;
				if (!holdStartAngle.HasValue)
				{
					holdStartAngle = base.angle;
				}
				if (holdStartAngle < 90f || holdStartAngle > 270f)
				{
					sign = 1;
				}
				base.angle -= (float)sign * Global.spf * 150f * turnSpeed;
				base.angle = Helpers.to360(base.angle.Value);
				updateVel();
			}
			else if (base.owner.input.isHeld("down", base.owner))
			{
				int sign2 = -1;
				if (!holdStartAngle.HasValue)
				{
					holdStartAngle = base.angle;
				}
				if (holdStartAngle < 90f || holdStartAngle > 270f)
				{
					sign2 = 1;
				}
				base.angle += (float)sign2 * Global.spf * 150f * turnSpeed;
				base.angle = Helpers.to360(base.angle.Value);
				updateVel();
			}
			else
			{
				holdStartAngle = null;
			}
		}
		if (time > 0.5f && (base.owner.input.isPressed("shoot", base.owner) || base.owner.input.isPressed("special1", base.owner)))
		{
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		destroySelf();
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer)
		{
			if (base.owner.character != null && base.owner.character.sniperMissileProj == this)
			{
				base.owner.character.playSound("grenadeExplode");
			}
			new SniperMissileExplosionProj(weapon, pos, xDir, Helpers.clamp(MathF.Ceiling(1f + time), 2, 1000), base.owner, base.owner.getNextActorNetId());
		}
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
		return base.owner.alliance == healerAlliance;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
		health += healAmount;
		if (health > maxHealth)
		{
			health = maxHealth;
		}
	}
}
